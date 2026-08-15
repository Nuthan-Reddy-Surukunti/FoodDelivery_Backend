using System.ComponentModel.DataAnnotations;

namespace FoodDelivery.Application.DTOs.Category;

public class CategoryRequest
{
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = null!;
    public bool IsActive { get; set; } = true;
}
