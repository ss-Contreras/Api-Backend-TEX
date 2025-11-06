using System.ComponentModel.DataAnnotations;

public class CategoryCreateDTO
{
    [Required]
    [MaxLength(200)]
    public string Name { get; set; }

    [MaxLength(1000)]
    public string? Description { get; set; }
}
