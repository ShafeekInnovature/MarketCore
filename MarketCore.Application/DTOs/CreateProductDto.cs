using System.ComponentModel.DataAnnotations;

namespace MarketCore.Application.DTOs;

public class CreateProductDto
{
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(500)]
    public string Description { get; set; } = string.Empty;

    [Range(typeof(decimal), "0.01", "1000000", ErrorMessage = "Price must be greater than zero.")]
    public decimal Price { get; set; }
}
