using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class ProductVariant : BaseModel
    {
        [Key]
        public int ProductVariantId { get; set; }
        public int ProductId { get; set; }
        public Product? Product { get; set; }
        public string? VariantType { get; set; } // e.g., "Color", "Size"
        public string? VariantValue { get; set; } // e.g., "Red", "Large"
        public int StockQuantity { get; set; }
        [Column(TypeName = "decimal(18, 2)")]
        public decimal? PriceAdjustment { get; set; } // Optional price adjustment for this variant
    }


}
