using FoodDelivery.Domain.Enums;

namespace FoodDelivery.Application.DTOs.PartnerApplication;

public class CreatePartnerApplicationRequest
{
    /// <summary>
    /// The type of partner the user is applying to become.
    /// Restaurant = applying for RestaurantOwner role.
    /// Delivery = applying for DeliveryPartner role.
    /// </summary>
    public PartnerApplicationType ApplicationType { get; set; }
}
