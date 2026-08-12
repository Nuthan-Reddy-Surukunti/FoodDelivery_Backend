using FoodDelivery.Application.Interfaces.Repositories;
using FoodDelivery.Domain.Entities;
using FoodDelivery.Domain.Enums;
using FoodDelivery.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace FoodDelivery.Infrastructure.Repositories;

public class PartnerApplicationRepository : IPartnerApplicationRepository
{
    private readonly ApplicationDbContext _context;

    public PartnerApplicationRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<PartnerApplication?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return await _context.PartnerApplications
            .AsNoTracking()
            .FirstOrDefaultAsync(
                p => p.PartnerApplicationId == id,
                cancellationToken);
    }

    public async Task<PartnerApplication?> GetByUserIdAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        return await _context.PartnerApplications
            .AsNoTracking()
            .FirstOrDefaultAsync(
                p => p.UserId == userId,
                cancellationToken);
    }

    public async Task<IEnumerable<PartnerApplication>> GetPendingApplicationsAsync(
        CancellationToken cancellationToken = default)
    {
        return await _context.PartnerApplications
            .AsNoTracking()
            .Where(p => p.Status == PartnerApplicationStatus.Pending)
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> ExistsByUserIdAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        return await _context.PartnerApplications
            .AnyAsync(
                p => p.UserId == userId,
                cancellationToken);
    }

    public async Task AddAsync(
        PartnerApplication application,
        CancellationToken cancellationToken = default)
    {
        await _context.PartnerApplications
            .AddAsync(application, cancellationToken);
    }

    public void Update(PartnerApplication application)
    {
        _context.PartnerApplications.Update(application);
    }

    public async Task SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }
}
