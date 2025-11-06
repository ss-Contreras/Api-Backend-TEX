using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace EcommerceTEX_APIv01.Models
{
    public class ProductCreateDTO
    {
        [Required]
        [MaxLength(200)]
        public string Name { get; set; }

        [Required]
        [MaxLength(2000)]
        public string Description { get; set; }

        [Required]
        [Range(0.01, double.MaxValue)]
        public decimal Price { get; set; }

        [Range(0.01, double.MaxValue)]
        public decimal? DiscountPrice { get; set; }

        [Required]
        public int CategoryId { get; set; }

        [Range(0, int.MaxValue)]
        public int StockQuantity { get; set; } = 0;

        public bool TrackInventory { get; set; } = true;
        public bool IsPublished { get; set; } = true;

        public IFormFile MainImage { get; set; }
        public List<IFormFile> AdditionalImages { get; set; } = new();
    }
}