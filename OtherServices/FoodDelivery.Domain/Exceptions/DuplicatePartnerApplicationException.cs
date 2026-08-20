namespace FoodDelivery.Domain.Exceptions;

public class DuplicatePartnerApplicationException : Exception
{
    public DuplicatePartnerApplicationException(string message)
        : base(message)
    {
    }

    public DuplicatePartnerApplicationException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
