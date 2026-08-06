using FoodDelivery.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FoodDelivery.Infrastructure.Persistence.Configurations;

public class MenuItemConfigurations : IEntityTypeConfiguration<MenuItem>
{
    public void Configure(EntityTypeBuilder<MenuItem> builder)
    {
        builder.HasKey(m => m.MenuItemId);

        builder.Property(m => m.RestaurantId).IsRequired();

        builder.Property(m => m.CategoryId).IsRequired();

        builder.Property(m => m.Name).IsRequired().HasMaxLength(150);

        builder.Property(m => m.Description).HasMaxLength(500);

        builder.Property(m => m.Price).IsRequired().HasPrecision(18, 2);

        builder.Property(m => m.ImageUrl).HasMaxLength(250);

        builder.Property(m => m.IsAvailable).IsRequired();

        builder.Property(m => m.PreparationTime).IsRequired();

        builder.Property(m => m.CreatedAt).IsRequired();

        builder.HasOne(m => m.Restaurant).WithMany(r => r.MenuItems)
            .HasForeignKey(m => m.RestaurantId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(m => m.Category).WithMany(c => c.MenuItems)
            .HasForeignKey(m => m.CategoryId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(m => m.OrderItems).WithOne(oi => oi.MenuItem)
            .HasForeignKey(oi => oi.MenuItemId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
