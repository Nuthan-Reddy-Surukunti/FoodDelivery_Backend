using FoodDelivery.Domain.Enums;

namespace FoodDelivery.Application.DTOs.PartnerApplication;

public class PartnerApplicationResponse
{
    /// <summary>Unique identifier of the partner application.</summary>
    public Guid PartnerApplicationId { get; set; }

    /// <summary>The user who submitted the application.</summary>
    public Guid UserId { get; set; }

    /// <summary>Type of partner applied for: Restaurant or Delivery.</summary>
    public PartnerApplicationType ApplicationType { get; set; }

    /// <summary>Current status of the application: Pending, Approved, or Rejected.</summary>
    public PartnerApplicationStatus Status { get; set; }

    /// <summary>UTC timestamp when the application was submitted.</summary>
    public DateTime SubmittedAt { get; set; }

    /// <summary>UTC timestamp when the application was reviewed. Null if not yet reviewed.</summary>
    public DateTime? ReviewedAt { get; set; }

    /// <summary>Admin user ID who reviewed the application. Null if not yet reviewed.</summary>
    public Guid? ReviewedBy { get; set; }

    /// <summary>Optional remarks from the reviewing admin.</summary>
    public string? Remarks { get; set; }
}
