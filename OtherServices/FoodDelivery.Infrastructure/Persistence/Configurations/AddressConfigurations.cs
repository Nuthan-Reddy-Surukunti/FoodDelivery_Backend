using FoodDelivery.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FoodDelivery.Infrastructure.Persistence.Configurations;

public class AddressConfigurations : IEntityTypeConfiguration<Address>
{
    public void Configure(EntityTypeBuilder<Address> builder)
    {
        builder.HasKey(a => a.AddressId);

        builder.Property(a => a.UserId).IsRequired().HasMaxLength(100);

        builder.Property(a => a.AddressLine1).IsRequired().HasMaxLength(250);

        builder.Property(a => a.AddressLine2).HasMaxLength(250);

        builder.Property(a => a.City).IsRequired().HasMaxLength(100);

        builder.Property(a => a.State).IsRequired().HasMaxLength(100);

        builder.Property(a => a.PostalCode).IsRequired().HasMaxLength(20);

        builder.Property(a => a.Latitude).IsRequired();

        builder.Property(a => a.Longitude).IsRequired();

        builder.Property(a => a.IsDefault).IsRequired();

        builder.Property(a => a.CreatedAt).IsRequired();

        builder.HasMany(a => a.Orders).WithOne(o => o.Address)
            .HasForeignKey(o => o.AddressId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
