using EcommerceTEX_APIv01.Models;
using System.ComponentModel.DataAnnotations;

public class ProductTag
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(50)]
    public string Name { get; set; }

    public ICollection<Product> Products { get; set; } = new List<Product>();
}