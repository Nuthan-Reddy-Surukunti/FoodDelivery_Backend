namespace FoodDelivery.Domain.Exceptions;

public class MenuItemUnavailableException : Exception
{
    public MenuItemUnavailableException(string itemName)
        : base($"Menu item '{itemName}' is currently unavailable.")
    {
    }

    public MenuItemUnavailableException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
