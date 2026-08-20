namespace FoodDelivery.Domain.Exceptions;

public class InvalidOrderStatusTransitionException : Exception
{
    public InvalidOrderStatusTransitionException(string message)
        : base(message)
    {
    }
}
