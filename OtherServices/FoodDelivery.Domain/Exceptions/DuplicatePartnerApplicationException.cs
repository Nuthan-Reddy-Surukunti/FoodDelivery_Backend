namespace FoodDelivery.Domain.Exceptions;

public class DuplicatePartnerApplicationException : Exception
{
    public DuplicatePartnerApplicationException(string message)
        : base(message)
    {
    }
}
