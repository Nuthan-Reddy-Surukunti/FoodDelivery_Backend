using FoodDelivery.Domain.Enums;

namespace FoodDelivery.Application.DTOs.PartnerApplication;

public class ReviewPartnerApplicationRequest
{
    /// <summary>
    /// The decision for the application: Approve or Reject.
    /// </summary>
    public PartnerApplicationDecision Decision { get; set; }

    /// <summary>
    /// Optional or required remarks from the reviewing admin.
    /// </summary>
    public string? Remarks { get; set; }
}
