using AuthService.Application.Interfaces;
using AuthService.Domain.Constants;
using AuthService.Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace AuthService.Infrastructure.Identity.Services;

public class UserRoleService : IUserRoleService
{
    private readonly UserManager<ApplicationUser> _userManager;

    public UserRoleService(UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager ?? throw new ArgumentNullException(nameof(userManager));
    }

    public async Task ChangeUserRoleAsync(Guid userId, string applicationType)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString());
        if (user == null)
        {
            throw new KeyNotFoundException($"User with ID '{userId}' was not found.");
        }

        string targetRole;
        if (string.Equals(applicationType, "Restaurant", StringComparison.OrdinalIgnoreCase))
        {
            targetRole = Roles.RestaurantOwner;
        }
        else if (string.Equals(applicationType, "Delivery", StringComparison.OrdinalIgnoreCase))
        {
            targetRole = Roles.DeliveryPartner;
        }
        else
        {
            throw new ArgumentException($"Invalid application type '{applicationType}'. Allowed values are 'Restaurant' and 'Delivery'.");
        }

        var isInTargetRole = await _userManager.IsInRoleAsync(user, targetRole);
        if (isInTargetRole)
        {
            throw new InvalidOperationException($"User already has the '{applicationType}' role.");
        }

        var isInCustomerRole = await _userManager.IsInRoleAsync(user, Roles.Customer);
        if (isInCustomerRole)
        {
            await _userManager.RemoveFromRoleAsync(user, Roles.Customer);
        }

        var result = await _userManager.AddToRoleAsync(user, targetRole);
        if (!result.Succeeded)
        {
            var errors = string.Join(", ", result.Errors.Select(e => e.Description));
            throw new InvalidOperationException($"Failed to assign '{applicationType}' role: {errors}");
        }
    }
}
