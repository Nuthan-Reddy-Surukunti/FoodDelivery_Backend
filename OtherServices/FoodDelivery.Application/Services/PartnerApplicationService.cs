using FoodDelivery.Application.DTOs.PartnerApplication;
using FoodDelivery.Application.Interfaces.Repositories;
using FoodDelivery.Application.Interfaces.Services;
using FoodDelivery.Domain.Entities;
using FoodDelivery.Domain.Enums;
using FoodDelivery.Domain.Exceptions;

namespace FoodDelivery.Application.Services;

public class PartnerApplicationService : IPartnerApplicationService
{
    private readonly IPartnerApplicationRepository _partnerApplicationRepository;
    private readonly IAuthServiceClient _authServiceClient;

    public PartnerApplicationService(
        IPartnerApplicationRepository partnerApplicationRepository,
        IAuthServiceClient authServiceClient)
    {
        _partnerApplicationRepository = partnerApplicationRepository
            ?? throw new ArgumentNullException(nameof(partnerApplicationRepository));
        _authServiceClient = authServiceClient
            ?? throw new ArgumentNullException(nameof(authServiceClient));
    }

    public async Task<PartnerApplicationResponse> ApplyAsync(
        Guid userId,
        CreatePartnerApplicationRequest request,
        CancellationToken cancellationToken = default)
    {
        var alreadyExists = await _partnerApplicationRepository.ExistsByUserIdAsync(userId, cancellationToken);
        if (alreadyExists)
        {
            throw new DuplicatePartnerApplicationException(
                $"User with ID '{userId}' already has an existing partner application.");
        }

        var application = new PartnerApplication
        {
            PartnerApplicationId = Guid.NewGuid(),
            UserId = userId,
            ApplicationType = request.ApplicationType,
            Status = PartnerApplicationStatus.Pending,
            SubmittedAt = DateTime.UtcNow,
            ReviewedAt = null,
            ReviewedBy = null,
            Remarks = null
        };

        await _partnerApplicationRepository.AddAsync(application, cancellationToken);
        await _partnerApplicationRepository.SaveChangesAsync(cancellationToken);

        return MapToPartnerApplicationResponse(application);
    }

    public async Task<IEnumerable<PartnerApplicationSummaryResponse>> GetPendingApplicationsAsync(
        CancellationToken cancellationToken = default)
    {
        var applications = await _partnerApplicationRepository.GetPendingApplicationsAsync(cancellationToken);

        return applications.Select(MapToPartnerApplicationSummaryResponse);
    }

    public async Task<PartnerApplicationResponse> ReviewAsync(
        Guid applicationId,
        Guid reviewedBy,
        ReviewPartnerApplicationRequest request,
        CancellationToken cancellationToken = default)
    {
        // 1. Load PartnerApplication
        var application = await _partnerApplicationRepository.GetByIdAsync(applicationId, cancellationToken);

        // 2. Validate application exists and Status == Pending
        if (application == null)
        {
            throw new KeyNotFoundException(
                $"Partner application with ID '{applicationId}' was not found.");
        }

        if (application.Status != PartnerApplicationStatus.Pending)
        {
            throw new InvalidOperationException(
                $"Only Pending applications can be reviewed. Current status: '{application.Status}'.");
        }

        if (request.Decision == PartnerApplicationDecision.Approve)
        {
            // 3. Determine ApplicationType for AuthService
            string applicationType;
        
            if (application.ApplicationType == PartnerApplicationType.Restaurant)
            {
                applicationType = "Restaurant";
            }
            else if (application.ApplicationType == PartnerApplicationType.Delivery)
            {
                applicationType = "Delivery";
            }
            else
            {
                throw new InvalidOperationException(
                    $"Unsupported application type '{application.ApplicationType}'.");
            }
        
            // 4. Call AuthService to update Identity roles
            await _authServiceClient.ChangeUserRoleAsync(
                application.UserId,
                applicationType,
                cancellationToken);
        
            // 5. Only after AuthService returns success: Update status and save
            application.Status = PartnerApplicationStatus.Approved;
        }
        else if (request.Decision == PartnerApplicationDecision.Reject)
        {
            application.Status = PartnerApplicationStatus.Rejected;
        }
        else
        {
            throw new ArgumentException(
                $"Invalid decision '{request.Decision}'. Allowed values are Approve or Reject.");
        }

        application.ReviewedAt = DateTime.UtcNow;
        application.ReviewedBy = reviewedBy;
        application.Remarks = request.Remarks;

        _partnerApplicationRepository.Update(application);
        await _partnerApplicationRepository.SaveChangesAsync(cancellationToken);

        return MapToPartnerApplicationResponse(application);
    }

    private static PartnerApplicationResponse MapToPartnerApplicationResponse(PartnerApplication application)
    {
        return new PartnerApplicationResponse
        {
            PartnerApplicationId = application.PartnerApplicationId,
            UserId = application.UserId,
            ApplicationType = application.ApplicationType,
            Status = application.Status,
            SubmittedAt = application.SubmittedAt,
            ReviewedAt = application.ReviewedAt,
            ReviewedBy = application.ReviewedBy,
            Remarks = application.Remarks
        };
    }

    private static PartnerApplicationSummaryResponse MapToPartnerApplicationSummaryResponse(
        PartnerApplication application)
    {
        return new PartnerApplicationSummaryResponse
        {
            PartnerApplicationId = application.PartnerApplicationId,
            UserId = application.UserId,
            ApplicationType = application.ApplicationType,
            Status = application.Status,
            SubmittedAt = application.SubmittedAt
        };
    }
}
