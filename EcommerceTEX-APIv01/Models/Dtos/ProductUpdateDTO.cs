using System.ComponentModel.DataAnnotations;

namespace EcommerceTEX_APIv01.Models
{
    public class ProductUpdateDTO : ProductCreateDTO
    {
        [Required]
        public int Id { get; set; }
        public bool RemoveMainImage { get; set; }
        public List<int> ImagesToRemove { get; set; } = new();
    }
}