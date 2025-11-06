using Domain.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs.ProductDto
{
    public class GetProductDto
    {
        public int ProductId { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public decimal? Price { get; set; }
        public int? Stock { get; set; }
        public bool? IsAvailable { get; set; }
        public string? SKU { get; set; }
        public int CategoryId { get; set; }
        public bool? Status { get; set; }
        //public ICollection<ProductVariant>? ProductVariants { get; set; }
        // Optional: Collection of reviews for the product
        //public ICollection<Review>? Reviews { get; set; }
        public ICollection<ProductImage>? Images { get; set; }

    }
}
