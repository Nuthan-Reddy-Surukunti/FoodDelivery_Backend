using FoodDelivery.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FoodDelivery.Infrastructure.Persistence.Configurations;

public class OrderConfigurations : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.HasKey(o => o.OrderId);

        builder.Property(o => o.UserId).IsRequired().HasMaxLength(100);

        builder.Property(o => o.RestaurantId).IsRequired();

        builder.Property(o => o.AddressId).IsRequired();

        builder.Property(o => o.OrderStatus).IsRequired();

        builder.Property(o => o.PaymentStatus).IsRequired();

        builder.Property(o => o.TotalAmount).IsRequired().HasPrecision(18, 2);

        builder.Property(o => o.OrderedAt).IsRequired();

        builder.Property(o => o.DeliveredAt);

        builder.HasOne(o => o.Restaurant).WithMany(r => r.Orders)
            .HasForeignKey(o => o.RestaurantId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(o => o.Address).WithMany(a => a.Orders)
            .HasForeignKey(o => o.AddressId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(o => o.OrderItems).WithOne(oi => oi.Order)
            .HasForeignKey(oi => oi.OrderId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(o => o.DeliveryAssignment).WithOne(d => d.Order)
            .HasForeignKey<DeliveryAssignment>(d => d.OrderId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
