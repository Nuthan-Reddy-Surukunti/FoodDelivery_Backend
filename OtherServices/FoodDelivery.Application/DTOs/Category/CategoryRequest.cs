namespace FoodDelivery.Application.DTOs.Category;

public class CategoryRequest
{
    public string Name { get; set; } = null!;
    public bool IsActive { get; set; } = true;
}
