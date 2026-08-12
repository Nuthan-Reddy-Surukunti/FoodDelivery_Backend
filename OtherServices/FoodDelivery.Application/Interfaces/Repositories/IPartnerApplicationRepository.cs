using FoodDelivery.Domain.Entities;
using FoodDelivery.Domain.Enums;

namespace FoodDelivery.Application.Interfaces.Repositories;

public interface IPartnerApplicationRepository
{
    // Queries
    Task<PartnerApplication?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<PartnerApplication?> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);

    Task<IEnumerable<PartnerApplication>> GetPendingApplicationsAsync(CancellationToken cancellationToken = default);

    Task<bool> ExistsByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);

    // Commands
    Task AddAsync(PartnerApplication application, CancellationToken cancellationToken = default);

    void Update(PartnerApplication application);

    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
