using AuthService.Domain.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace AuthService.Infrastructure.Persistence;

public class AuthDbContext : IdentityDbContext<ApplicationUser, ApplicationRole, Guid>
{
    public AuthDbContext(DbContextOptions<AuthDbContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<ApplicationUser>(entity =>
        {
            entity.Property(u => u.FirstName)
                  .HasMaxLength(100)
                  .IsRequired();

            entity.Property(u => u.LastName)
                  .HasMaxLength(100)
                  .IsRequired();

            entity.Property(u => u.CreatedAt)
                  .IsRequired();
        });

        builder.Entity<ApplicationRole>(entity =>
        {
            entity.Property(r => r.Description)
                  .HasMaxLength(250);

            entity.Property(r => r.CreatedAt)
                  .IsRequired();
        });
    }
}