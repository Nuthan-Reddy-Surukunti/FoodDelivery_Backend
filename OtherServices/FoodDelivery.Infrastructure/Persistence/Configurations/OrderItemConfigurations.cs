using FoodDelivery.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FoodDelivery.Infrastructure.Persistence.Configurations;

public class OrderItemConfigurations : IEntityTypeConfiguration<OrderItem>
{
    public void Configure(EntityTypeBuilder<OrderItem> builder)
    {
        builder.HasKey(oi => oi.OrderItemId);

        builder.Property(oi => oi.OrderId).IsRequired();

        builder.Property(oi => oi.MenuItemId).IsRequired();

        builder.Property(oi => oi.ItemName).IsRequired().HasMaxLength(200);

        builder.Property(oi => oi.UnitPrice).IsRequired().HasPrecision(18, 2);

        builder.Property(oi => oi.Quantity).IsRequired();

        builder.Property(oi => oi.LineTotal).IsRequired().HasPrecision(18, 2);

        builder.HasOne(oi => oi.Order).WithMany(o => o.OrderItems)
            .HasForeignKey(oi => oi.OrderId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(oi => oi.MenuItem).WithMany(m => m.OrderItems)
            .HasForeignKey(oi => oi.MenuItemId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
