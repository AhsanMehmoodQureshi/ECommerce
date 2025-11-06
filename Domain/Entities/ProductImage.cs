using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{

    public class ProductImage
    {
        [Key]
        public int ImageId { get; set; }

        [MaxLength(300)]
        public string? ImageUrl { get; set; }
        public int ProductId { get; set; }
        [ForeignKey("ProductId")]
        public Product? Product { get; set; }
        public int DisplayOrder { get; set; } // To order images (e.g., main image first)
        public bool IsMain { get; set; }
    }


}
