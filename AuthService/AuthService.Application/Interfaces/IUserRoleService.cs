namespace AuthService.Application.Interfaces;

public interface IUserRoleService
{
    Task ChangeUserRoleAsync(
        Guid userId,
        string applicationType);
}
