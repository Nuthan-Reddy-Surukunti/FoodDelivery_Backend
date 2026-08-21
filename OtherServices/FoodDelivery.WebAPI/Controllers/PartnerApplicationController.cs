using System.Security.Claims;
using FoodDelivery.Application.DTOs.PartnerApplication;
using FoodDelivery.Application.Interfaces.Services;
using FoodDelivery.Domain.Exceptions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FoodDelivery.WebAPI.Controllers;

[ApiController]
[Route("api/partner-applications")]
public class PartnerApplicationController : ControllerBase
{
    private readonly IPartnerApplicationService _partnerApplicationService;

    public PartnerApplicationController(IPartnerApplicationService partnerApplicationService)
    {
        _partnerApplicationService = partnerApplicationService
            ?? throw new ArgumentNullException(nameof(partnerApplicationService));
    }

    /// <summary>
    /// Customer submits a partner application.
    /// UserId is extracted from the JWT claim — it is NOT taken from the request body.
    /// </summary>
    [HttpPost]
    [Authorize(Roles = "Customer")]
    public async Task<IActionResult> Apply(
        [FromBody] CreatePartnerApplicationRequest request,
        CancellationToken cancellationToken)
    {
        var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out var userId))
        {
            return Unauthorized();
        }

        try
        {
            var result = await _partnerApplicationService.ApplyAsync(userId, request, cancellationToken);
            return CreatedAtAction(nameof(Apply), new { applicationId = result.PartnerApplicationId }, result);
        }
        catch (DuplicatePartnerApplicationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(
                StatusCodes.Status500InternalServerError,
                new { message = "An unexpected error occurred." });
        }
    }
}
