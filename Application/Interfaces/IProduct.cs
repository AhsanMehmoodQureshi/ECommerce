using Application.DTOs.ProductDto;
using Domain.Entities;


namespace Application.Interfaces
{
    public interface IProduct
    {
        //T Get<T>() where T : class;
        Task<Product?> CreateProduct(CreateProductDto createProductDto,Guid userId);
        Task<bool> checkImages(UpdateProductDto updateProductDto);
        Task<Product?> UpdateProduct(UpdateProductDto updateProductDto,Guid userId);
        Task<List<GetProductDto>> ProductList();
        Task<bool> DeleteProduct(int ID);
    }
}
