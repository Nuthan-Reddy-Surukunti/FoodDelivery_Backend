using FoodDelivery.Domain.Entities;
using FoodDelivery.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FoodDelivery.Infrastructure.Persistence.Configurations;

public class PartnerApplicationConfiguration : IEntityTypeConfiguration<PartnerApplication>
{
    public void Configure(EntityTypeBuilder<PartnerApplication> builder)
    {
        builder.HasKey(p => p.PartnerApplicationId);

        builder.Property(p => p.UserId)
            .IsRequired();

        builder.Property(p => p.ApplicationType)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.Property(p => p.Status)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.Property(p => p.SubmittedAt)
            .IsRequired();

        builder.Property(p => p.ReviewedAt)
            .IsRequired(false);

        builder.Property(p => p.ReviewedBy)
            .IsRequired(false);

        builder.Property(p => p.Remarks)
            .HasMaxLength(500)
            .IsRequired(false);

       
    }
}
