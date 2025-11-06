
using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations.Schema;


namespace Application.DTOs.ProductDto
{
    public class UpdateProductDto
    {
        public int ProductId { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        [Column(TypeName = "decimal(18,2)")]
        public decimal? Price { get; set; }
        public int? Stock { get; set; }
        //public string? ImageUrl { get; set; }
        public bool? IsAvailable { get; set; }
        public string? SKU { get; set; }
        public int CategoryId { get; set; }
        public bool? Status { get; set; } = true;
        public List<int> DeleteImageIds { get; set; } = [];
        public List<IFormFile>? ImageFiles { get; set; }
        //public List<UpdateProductImageDto>? ProductImages { get; set; }
    }
}
