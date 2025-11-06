
using System.ComponentModel.DataAnnotations;
using Application.UseCases;

namespace Application.DTOs.CategoryDto
{
    public class CreateCategoryDto
    {
        [Display(Name = "Category name")]
        [ValidName(3, 50)]
        public string? Name { get; set; }
        public string? Description { get; set; }
       
    }
}
