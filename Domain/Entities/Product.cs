using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class Product: BaseModel
    {
        [Key]
        public int ProductId { get; set; }
        [MaxLength(100)]
        public string? Name { get; set; }
        [MaxLength(500)]
        public string? Description { get; set; }
        [Column(TypeName = "decimal(18,2)")]
        public decimal? Price { get; set; }
        public int? Stock { get; set; }
        //[MaxLength(50)]
        //public string? ImageUrl { get; set; }
        public bool? IsAvailable { get; set; }
        public string? SKU { get; set; }
        public int CategoryId { get; set; }
        public bool? Status { get; set; }
        // Optional: Collection of product variants (e.g., size, color)
        public ICollection<ProductVariant>? ProductVariants { get; set; }
        // Optional: Collection of reviews for the product
        public ICollection<Review>? Reviews { get; set; }
        public ICollection<ProductImage>? Images { get; set; }


    }
}
