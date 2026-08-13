using FoodDelivery.Domain.Entities;

namespace FoodDelivery.Application.Interfaces.Repositories;

public interface IDeliveryAssignmentRepository
{
    Task<DeliveryAssignment?> GetByOrderIdAsync(Guid orderId, CancellationToken cancellationToken = default);

    Task<bool> IsOrderAssignedAsync(Guid orderId, CancellationToken cancellationToken = default);

    Task AddAsync(DeliveryAssignment deliveryAssignment, CancellationToken cancellationToken = default);

    void Update(DeliveryAssignment deliveryAssignment);

    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
