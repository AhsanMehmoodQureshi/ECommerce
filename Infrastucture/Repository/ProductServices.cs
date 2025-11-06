using Application.DTOs.CategoryDto;
using Application.DTOs.ProductDto;
using Application.Interfaces;
using AutoMapper;
using Domain.Entities;
using Infrastucture.Database;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Linq;

namespace Infrastructure.Repository
{
    public class ProductServices(ApplicationDbContext _context, IMapper _mapper, IFileService _fileService) : IProduct
    {
        public async Task<bool> checkImages(UpdateProductDto updateProductDto)
        {
            return await _context.ProductImages.Where(x => x.ProductId == updateProductDto.ProductId &&
                !updateProductDto.DeleteImageIds.Contains(x.ImageId)).AnyAsync();
        }
        public async Task<Product?> CreateProduct(CreateProductDto createProductDto, Guid userId)
        {
            var category = await _context.Categories.FirstOrDefaultAsync(c => c.CategoryId == createProductDto.CategoryId && c.Status == true);
            if (category == null)
                return null;
            var product = _mapper.Map<Product>(createProductDto);
            if (createProductDto.ImageFiles != null && createProductDto.ImageFiles.Any())
            {
                product.Images = new List<ProductImage>();
                foreach (var file in createProductDto.ImageFiles)
                {
                    // In a real application, upload to cloud storage (Azure Blob, AWS S3)
                    // For now, let's simulate a URL
                    var imageUrl = await _fileService.SaveImageAsync(file);
                    product.Images.Add(new ProductImage
                    {
                        ImageUrl = imageUrl,
                        DisplayOrder = product.Images.Count + 1,
                        IsMain = product.Images.Count == 0 // First image as main
                    });
                }
            }
            product.CreatedAt = DateTime.UtcNow;
            product.AddedBy = userId;
            await _context.AddAsync(product);
            await _context.SaveChangesAsync();
            return product;

        }
        public async Task<List<GetProductDto>> ProductList()
        {
            return await _context.Products.Select(x => new GetProductDto
            {
                ProductId = x.ProductId,
                Name = x.Name,
                Description = x.Description,
                Price = x.Price,
                Stock = x.Stock,
                IsAvailable = x.IsAvailable,
                SKU = x.SKU,
                CategoryId = x.CategoryId,
                Status = x.Status,
                Images = x.Images,
            }).ToListAsync();
        }
        public async Task<Product?> UpdateProduct(UpdateProductDto updateProductDto, Guid userId)
        {
            var productData = await _context.Products.Include(p => p.Images)
        .FirstOrDefaultAsync(p => p.ProductId == updateProductDto.ProductId);
            if (productData == null)
            {
                return null;
            }
            var updateProduct = _mapper.Map(updateProductDto, productData);
            updateProduct.UpdatedAt = DateTime.UtcNow;
            updateProduct.LastUpdatedBy = userId;
            var deleteImageIdsHashSet = updateProductDto.DeleteImageIds.ToHashSet();
            var checkImages = await _context.ProductImages.Where(x => x.ProductId == updateProductDto.ProductId &&
                deleteImageIdsHashSet.Contains(x.ImageId)).ToListAsync();
            //  await _context.ProductImages.Where(x => updateProductDto.DeleteImageIds.Contains(x.ImageId)).ExecuteDeleteAsync();
            if (checkImages != null && checkImages.Count > 0)
            {
                foreach (var file in checkImages)
                {
                    if (!string.IsNullOrEmpty(file.ImageUrl))
                    {
                        bool imageUrl = await _fileService.DeleteImageFromFolder(file.ImageUrl ?? "");
                        if (imageUrl)
                        {
                            await _context.ProductImages.Where(x => x.ProductId == updateProductDto.ProductId &&
                        updateProductDto.DeleteImageIds.Contains(x.ImageId)).ExecuteDeleteAsync();
                        }
                    }
                }
            }
            if (updateProductDto.ImageFiles != null && updateProductDto.ImageFiles.Count > 0)
            {
                if (productData.Images == null)
                    productData.Images = new List<ProductImage>();
                foreach (var file in updateProductDto.ImageFiles)
                {
                    var imageUrl = await _fileService.SaveImageAsync(file);
                    productData.Images.Add(new ProductImage
                    {
                        ImageUrl = imageUrl,
                        DisplayOrder = productData.Images.Count + 1,
                        IsMain = productData.Images.Count == 0 // First image as main
                    });
                }
            }
            await _context.SaveChangesAsync();
            return updateProduct;
        }
        public async Task<bool> DeleteProduct(int ID)
        {
            var product = await _context.Products
        .Include(p => p.Images)
        .FirstOrDefaultAsync(p => p.ProductId == ID);

            if (product == null)
            {
                return false;
            }
            var result= await _context.Products.Where(x => x.ProductId == ID).ExecuteDeleteAsync() > 0;
            if (result) {
                foreach (var file in product.Images ?? [])
                {
                    if (!string.IsNullOrEmpty(file.ImageUrl))
                    {
                        await _fileService.DeleteImageFromFolder(file.ImageUrl ?? "");
                    }
                }
            }
            return result;
        }

    }
}
