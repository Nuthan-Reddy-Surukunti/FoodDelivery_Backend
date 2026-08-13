using FoodDelivery.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FoodDelivery.Infrastructure.Persistence.Configurations;

public class DeliveryAssignmentConfigurations : IEntityTypeConfiguration<DeliveryAssignment>
{
    public void Configure(EntityTypeBuilder<DeliveryAssignment> builder)
    {
        builder.HasKey(d => d.DeliveryAssignmentId);

        builder.Property(d => d.OrderId).IsRequired();

        builder.Property(d => d.DeliveryAgentId).IsRequired();

        builder.Property(d => d.Status).IsRequired();

        builder.Property(d => d.AssignedAt).IsRequired();

        builder.Property(d => d.AcceptedAt);

        builder.Property(d => d.PickedUpAt);

        builder.Property(d => d.DeliveredAt);

        builder.HasOne(d => d.Order).WithOne(o => o.DeliveryAssignment)
            .HasForeignKey<DeliveryAssignment>(d => d.OrderId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(d => d.OrderId).IsUnique();
    }
}
