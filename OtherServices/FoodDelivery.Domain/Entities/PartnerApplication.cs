using FoodDelivery.Domain.Enums;

namespace FoodDelivery.Domain.Entities;

public class PartnerApplication
{
    public Guid PartnerApplicationId { get; set; }

    public Guid UserId { get; set; }

    public PartnerApplicationType ApplicationType { get; set; }

    public PartnerApplicationStatus Status { get; set; }

    public DateTime SubmittedAt { get; set; }

    public DateTime? ReviewedAt { get; set; }

    public Guid? ReviewedBy { get; set; }

    public string? Remarks { get; set; }
}
