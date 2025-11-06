using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.DTOs.CategoryDto;
using Domain.Entities;

namespace Application.Interfaces
{
    public interface ICategory
    {
        Task<Category?> CreateCategory(CreateCategoryDto createCategoryDto,Guid userID);
        Task<Category?> UpdateCategory(UpdateCategoryDto updateCategoryDto,Guid userID);
        Task<List<GetCategoryDto>> GetCategoryList();
        Task<bool> DeleteCategory(int  categoryID);
    }
}
