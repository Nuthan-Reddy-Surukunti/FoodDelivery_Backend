using FoodDelivery.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FoodDelivery.Infrastructure.Persistence.Configurations;

public class PaymentConfigurations : IEntityTypeConfiguration<Payment>
{
    public void Configure(EntityTypeBuilder<Payment> builder)
    {
        builder.HasKey(p => p.PaymentId);

        builder.Property(p => p.OrderId).IsRequired();

        builder.Property(p => p.PaymentMethod).IsRequired();

        builder.Property(p => p.PaymentStatus).IsRequired();

        builder.Property(p => p.Amount).IsRequired().HasPrecision(18, 2);

        builder.Property(p => p.TransactionReference).HasMaxLength(200);

        builder.Property(p => p.PaidAt);

        builder.Property(p => p.CreatedAt).IsRequired();

        builder.HasOne(p => p.Order).WithOne(o => o.Payment)
            .HasForeignKey<Payment>(p => p.OrderId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
