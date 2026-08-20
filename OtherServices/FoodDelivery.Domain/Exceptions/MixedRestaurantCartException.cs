namespace FoodDelivery.Domain.Exceptions;

public class MixedRestaurantCartException : Exception
{
    public MixedRestaurantCartException()
        : base("Cannot add items from a different restaurant. Please clear your current cart first.")
    {
    }

    public MixedRestaurantCartException(string message)
        : base(message)
    {
    }
}
