using AuthService.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;

namespace AuthService.Infrastructure.Identity.Seeders;

public class RoleSeeder
{
    public static async Task SeedAsync(IServiceProvider serviceProvider)
    {
        var roleManager = serviceProvider.GetRequiredService<RoleManager<ApplicationRole>>();
        string[] roles = {"Admin","Customer","RestaurantOwner","DeliveryPartner"};

        foreach(var role in roles)
        {
            if(!await roleManager.RoleExistsAsync(role))
            {
            await roleManager.CreateAsync(new ApplicationRole{Name=role,Description=$"{role} role"});
            }
        }
        
    }
}