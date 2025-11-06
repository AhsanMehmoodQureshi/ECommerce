using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class Review :BaseModel
    {
        [Key]
        public int ReviewId { get; set; }
        public int ProductId { get; set; }
        public Product? Product { get; set; }
        public int Rating { get; set; }
        [MaxLength(500)]
        public string? Comment { get; set; }

    }
}
