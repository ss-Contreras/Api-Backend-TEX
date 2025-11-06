using System.ComponentModel.DataAnnotations;

public class ProductTagCreateDTO
{
    [Required]
    [MaxLength(50)]
    public string Name { get; set; }
}
