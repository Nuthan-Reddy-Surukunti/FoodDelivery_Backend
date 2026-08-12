using FoodDelivery.Application.Interfaces.Repositories;
using FoodDelivery.Domain.Entities;
using FoodDelivery.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace FoodDelivery.Infrastructure.Repositories;

public class MenuItemRepository : IMenuItemRepository
{
    private readonly ApplicationDbContext _context;

    public MenuItemRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<MenuItem?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.MenuItems
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.MenuItemId == id, cancellationToken);
    }

    public async Task<IEnumerable<MenuItem>> GetByCategoryIdAsync(Guid categoryId, CancellationToken cancellationToken = default)
    {
        return await _context.MenuItems
            .AsNoTracking()
            .Where(m => m.CategoryId == categoryId)
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.MenuItems
            .AnyAsync(m => m.MenuItemId == id, cancellationToken);
    }

    public async Task<bool> ExistsByNameAsync(
        Guid categoryId,
        string name,
        Guid? excludeMenuItemId = null,
        CancellationToken cancellationToken = default)
    {
        return await _context.MenuItems
            .AnyAsync(
                m => m.CategoryId == categoryId
                     && m.Name == name
                     && (excludeMenuItemId == null || m.MenuItemId != excludeMenuItemId),
                cancellationToken);
    }

    public async Task AddAsync(MenuItem menuItem, CancellationToken cancellationToken = default)
    {
        await _context.MenuItems.AddAsync(menuItem, cancellationToken);
    }

    public void Update(MenuItem menuItem)
    {
        _context.MenuItems.Update(menuItem);
    }

    public void Delete(MenuItem menuItem)
    {
        _context.MenuItems.Remove(menuItem);
    }

    public async Task SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }
}
