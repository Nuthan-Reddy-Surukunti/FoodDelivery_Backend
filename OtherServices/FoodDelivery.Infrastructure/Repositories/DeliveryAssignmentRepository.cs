using FoodDelivery.Application.Interfaces.Repositories;
using FoodDelivery.Domain.Entities;
using FoodDelivery.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace FoodDelivery.Infrastructure.Repositories;

public class DeliveryAssignmentRepository : IDeliveryAssignmentRepository
{
    private readonly ApplicationDbContext _context;

    public DeliveryAssignmentRepository(ApplicationDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public async Task<DeliveryAssignment?> GetByOrderIdAsync(Guid orderId, CancellationToken cancellationToken = default)
    {
        return await _context.DeliveryAssignments
            .Include(d => d.Order)
            .FirstOrDefaultAsync(d => d.OrderId == orderId, cancellationToken);
    }

    public async Task<bool> IsOrderAssignedAsync(Guid orderId, CancellationToken cancellationToken = default)
    {
        return await _context.DeliveryAssignments
            .AnyAsync(d => d.OrderId == orderId, cancellationToken);
    }

    public async Task AddAsync(DeliveryAssignment deliveryAssignment, CancellationToken cancellationToken = default)
    {
        await _context.DeliveryAssignments.AddAsync(deliveryAssignment, cancellationToken);
    }

    public void Update(DeliveryAssignment deliveryAssignment)
    {
        _context.DeliveryAssignments.Update(deliveryAssignment);
    }

    public async Task SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }
}
