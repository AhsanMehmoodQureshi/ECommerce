using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.DTOs.CategoryDto;
using Application.Interfaces;
using AutoMapper;
using Domain.Entities;
using Infrastucture.Database;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repository
{
    public class CategoryServices(ApplicationDbContext _context, IMapper _mapper) : ICategory
    {
      
        public async Task<Category?> CreateCategory(CreateCategoryDto createCategoryDto,Guid userID)
        {
          
                var category = _mapper.Map<Category>(createCategoryDto);
                category.CreatedAt = DateTime.UtcNow;
                category.AddedBy= userID;
                await _context.Categories.AddAsync(category);
                await _context.SaveChangesAsync();
                return category;
           
        }

        public async Task<bool> DeleteCategory(int categoryID)
        {
            int affectedRows = await _context.Categories
                .Where(c => c.CategoryId == categoryID)
                //.ExecuteDeleteAsync(); permanent deleted.
                .ExecuteUpdateAsync(x => x.SetProperty(c => c.Status, false));

            return affectedRows > 0;
        }
        public async Task<List<GetCategoryDto>?> GetCategoryList()
        {
            return await _context.Categories.Where((x)=>x.Status==true).Select(
                c=>new GetCategoryDto
                {
                    CategoryId = c.CategoryId,
                    Name = c.Name,
                    Description = c.Description,
                    Status = c.Status,
                    Products = c.Products,
                }
                ).ToListAsync();
        }

        public async Task<Category?> UpdateCategory(UpdateCategoryDto updateCategoryDto, Guid userID)
        {
            var categoryData = await _context.Categories.FindAsync(updateCategoryDto.CategoryId);
            if (categoryData == null)
            {
                return null;
            }
            var category = _mapper.Map(updateCategoryDto,categoryData);
            category.LastUpdatedBy = userID;
            category.UpdatedAt = DateTime.UtcNow;
           // await _context.Categories.AddAsync(category);
            await _context.SaveChangesAsync();
            return category;
        }

    }
}
