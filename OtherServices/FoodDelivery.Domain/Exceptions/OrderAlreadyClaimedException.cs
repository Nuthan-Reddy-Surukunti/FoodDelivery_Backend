namespace FoodDelivery.Domain.Exceptions;

public class OrderAlreadyClaimedException : Exception
{
    public OrderAlreadyClaimedException()
        : base("This order has already been claimed by another delivery partner.")
    {
    }

    public OrderAlreadyClaimedException(string message)
        : base(message)
    {
    }

    public OrderAlreadyClaimedException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
