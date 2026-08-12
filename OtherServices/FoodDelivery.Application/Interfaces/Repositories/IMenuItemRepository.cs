using FoodDelivery.Domain.Entities;

namespace FoodDelivery.Application.Interfaces.Repositories;

public interface IMenuItemRepository
{
    Task<MenuItem?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<IEnumerable<MenuItem>> GetByCategoryIdAsync(Guid categoryId, CancellationToken cancellationToken = default);

    Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default);

    Task<bool> ExistsByNameAsync(
        Guid categoryId,
        string name,
        Guid? excludeMenuItemId = null,
        CancellationToken cancellationToken = default);

    Task AddAsync(MenuItem menuItem, CancellationToken cancellationToken = default);

    void Update(MenuItem menuItem);

    void Delete(MenuItem menuItem);

    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
