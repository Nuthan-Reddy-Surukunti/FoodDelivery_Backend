using FoodDelivery.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FoodDelivery.Infrastructure.Persistence.Configurations;

public class RestaurantConfigurations : IEntityTypeConfiguration<Restaurant>
{
    public void Configure(EntityTypeBuilder<Restaurant> builder)
    {
        builder.HasKey(r=>r.RestaurantId);

        builder.Property(r=>r.Name).IsRequired().HasMaxLength(100);

        builder.Property(r => r.Description).HasMaxLength(500);

        builder.Property(r => r.PhoneNumber).IsRequired().HasMaxLength(15);

        builder.Property(r => r.Address).IsRequired().HasMaxLength(250);

        builder.Property(r => r.City).IsRequired().HasMaxLength(50);

        builder.Property(r => r.CuisineType).IsRequired().HasMaxLength(50);

        builder.Property(r => r.OpeningTime).IsRequired();

        builder.Property(r => r.ClosingTime).IsRequired();

        builder.Property(r => r.IsOpen).IsRequired();

        builder.Property(r => r.IsApproved).IsRequired();

        builder.Property(r => r.CreatedAt).IsRequired();

        builder.Property(r => r.UpdatedAt).IsRequired();

        builder.HasMany(r => r.Categories)
       .WithOne(c => c.Restaurant)
       .HasForeignKey(c => c.RestaurantId)
       .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(r => r.MenuItems)
            .WithOne(m => m.Restaurant)
            .HasForeignKey(m => m.RestaurantId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(r => r.Orders)
            .WithOne(o => o.Restaurant)
            .HasForeignKey(o => o.RestaurantId)
            .OnDelete(DeleteBehavior.Cascade);

    }
}