using Domain.Entities;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs.ProductDto
{
    public class CreateProductDto
    {
        [Required(ErrorMessage = "Product name is required")]
        [MinLength(3, ErrorMessage = "Product name must be at least 3 characters")]
        [MaxLength(30, ErrorMessage = "Product name cannot exceed 100 characters")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "Product name can contain only letters and spaces")]
        public string? Name { get; set; }
        [Required(ErrorMessage = "Product Description is required")]
        [MinLength(3, ErrorMessage = "Product Description must be at least 3 characters")]
        [MaxLength(30, ErrorMessage = "Product Description cannot exceed 100 characters")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "Product Description can contain only letters and spaces")]
        public string? Description { get; set; }
        public decimal? Price { get; set; }
        public int? Stock { get; set; }
        //public string? ImageUrl { get; set; }
        public bool? IsAvailable { get; set; }
        public string? SKU { get; set; }
        public int CategoryId { get; set; }
        public bool? Status { get; set; } = true;
        public List<IFormFile>? ImageFiles { get; set; }

    }
}
