namespace FoodDelivery.Application.DTOs.Restaurant;

public class RestaurantSummaryResponse
{
    public Guid RestaurantId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string CuisineType { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public bool IsOpen { get; set; }
}
