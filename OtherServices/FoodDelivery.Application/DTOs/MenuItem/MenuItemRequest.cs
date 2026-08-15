using System.ComponentModel.DataAnnotations;

namespace FoodDelivery.Application.DTOs.MenuItem;

public class MenuItemRequest
{
    [Required]
    [MaxLength(150)]
    public string Name { get; set; } = null!;

    [MaxLength(500)]
    public string? Description { get; set; }

    [Range(0.01, 100000.00)]
    public decimal Price { get; set; }

    public bool IsAvailable { get; set; }

    [Range(0, 1440)]
    public int PreparationTime { get; set; }
}
