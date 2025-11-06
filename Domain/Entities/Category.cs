using Domain.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class Category : BaseModel
    {
        [Key]
        public int CategoryId { get; set; }
        [MaxLength(50)]
        public string? Name { get; set; }
        [MaxLength(500)]
        public string? Description { get; set; }
        public bool? Status { get; set; } = true;
        // Navigation property for products in this category
        public ICollection<Product>? Products { get; set; }
    }
}
