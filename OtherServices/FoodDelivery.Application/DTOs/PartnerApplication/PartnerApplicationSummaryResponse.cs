using FoodDelivery.Domain.Enums;

namespace FoodDelivery.Application.DTOs.PartnerApplication;

public class PartnerApplicationSummaryResponse
{
    /// <summary>Unique identifier of the partner application.</summary>
    public Guid PartnerApplicationId { get; set; }

    /// <summary>The user who submitted the application.</summary>
    public Guid UserId { get; set; }

    /// <summary>Type of partner applied for: Restaurant or Delivery.</summary>
    public PartnerApplicationType ApplicationType { get; set; }

    /// <summary>Current status of the application.</summary>
    public PartnerApplicationStatus Status { get; set; }

    /// <summary>UTC timestamp when the application was submitted.</summary>
    public DateTime SubmittedAt { get; set; }
}
