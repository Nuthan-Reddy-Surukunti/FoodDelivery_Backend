using FoodDelivery.Application.DTOs.PartnerApplication;

namespace FoodDelivery.Application.Interfaces.Services;

public interface IPartnerApplicationService
{
    Task<PartnerApplicationResponse> ApplyAsync(
        Guid userId,
        CreatePartnerApplicationRequest request,
        CancellationToken cancellationToken = default);

    Task<IEnumerable<PartnerApplicationSummaryResponse>> GetPendingApplicationsAsync(
        CancellationToken cancellationToken = default);

    Task<PartnerApplicationResponse> ReviewAsync(
        Guid applicationId,
        Guid reviewedBy,
        ReviewPartnerApplicationRequest request,
        CancellationToken cancellationToken = default);
}
