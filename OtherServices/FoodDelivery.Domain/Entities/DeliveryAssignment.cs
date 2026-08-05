
namespace FoodDelivery.Domain.Entities;

public class DeliveryAssignment
{
    public Guid DeliveryAssignmentId { get; set; }

    public Guid OrderId { get; set; }

    public string DeliveryAgentId { get; set; } = string.Empty;

    public DeliveryStatus Status { get; set; }

    public DateTime AssignedAt { get; set; }

    public DateTime? AcceptedAt { get; set; }

    public DateTime? PickedUpAt { get; set; }

    public DateTime? DeliveredAt { get; set; }


    // Navigation Property

    public Order Order { get; set; } = null!;
}