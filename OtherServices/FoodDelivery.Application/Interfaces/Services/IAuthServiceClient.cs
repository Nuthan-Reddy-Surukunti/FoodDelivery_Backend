namespace FoodDelivery.Application.Interfaces.Services;

public interface IAuthServiceClient
{
    Task ChangeUserRoleAsync(
        Guid userId,
        string applicationType,
        CancellationToken cancellationToken = default);
}
