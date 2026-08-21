using System.Security.Claims;
using FoodDelivery.Application.DTOs.PartnerApplication;
using FoodDelivery.Application.DTOs.Restaurant;
using FoodDelivery.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FoodDelivery.WebAPI.Controllers;

[ApiController]
[Route("api/admin")]
[Authorize(Roles = "Admin")]
public class AdminController : ControllerBase
{
    private readonly IPartnerApplicationService _partnerApplicationService;
    private readonly IRestaurantService _restaurantService;

    public AdminController(
        IPartnerApplicationService partnerApplicationService,
        IRestaurantService restaurantService)
    {
        _partnerApplicationService = partnerApplicationService
            ?? throw new ArgumentNullException(nameof(partnerApplicationService));
        _restaurantService = restaurantService
            ?? throw new ArgumentNullException(nameof(restaurantService));
    }

    /// <summary>
    /// Returns all partner applications with status Pending.
    /// </summary>
    [HttpGet("pending-applications")]
    public async Task<IActionResult> GetPendingApplications(CancellationToken cancellationToken)
    {
        try
        {
            var applications = await _partnerApplicationService.GetPendingApplicationsAsync(cancellationToken);
            return Ok(applications);
        }
        catch (Exception ex)
        {
            return StatusCode(
                StatusCodes.Status500InternalServerError,
                new { message = "An unexpected error occurred." });
        }
    }

    /// <summary>
    /// Reviews (approves or rejects) a partner application by its ID.
    /// ReviewedBy is extracted from the Admin's JWT claim.
    /// </summary>
    [HttpPut("partner-applications/{applicationId:guid}/review")]
    public async Task<IActionResult> ReviewApplication(
        Guid applicationId,
        [FromBody] ReviewPartnerApplicationRequest request,
        CancellationToken cancellationToken)
    {
        var adminIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrEmpty(adminIdClaim) || !Guid.TryParse(adminIdClaim, out var adminId))
        {
            return Unauthorized();
        }

        try
        {
            var result = await _partnerApplicationService.ReviewAsync(applicationId, adminId, request, cancellationToken);
            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (HttpRequestException ex)
        {
            return StatusCode(StatusCodes.Status502BadGateway, new { message = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(
                StatusCodes.Status500InternalServerError,
                new { message = "An unexpected error occurred." });
        }
    }

    /// <summary>
    /// Returns all pending restaurants awaiting approval.
    /// </summary>
    [HttpGet("pending-restaurants")]
    public async Task<IActionResult> GetPendingRestaurants(CancellationToken cancellationToken)
    {
        try
        {
            var restaurants = await _restaurantService.GetPendingRestaurantsAsync(cancellationToken);
            return Ok(restaurants);
        }
        catch (Exception ex)
        {
            return StatusCode(
                StatusCodes.Status500InternalServerError,
                new { message = "An unexpected error occurred." });
        }
    }

    /// <summary>
    /// Approves or deactivates a restaurant by its ID.
    /// </summary>
    [HttpPut("restaurants/{restaurantId:guid}/approval")]
    public async Task<IActionResult> ToggleRestaurantApproval(
        Guid restaurantId,
        [FromBody] ToggleRestaurantStatusRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var result = await _restaurantService.ToggleRestaurantStatusAsync(
                restaurantId,
                request.IsApproved,
                cancellationToken);
            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(
                StatusCodes.Status500InternalServerError,
                new { message = "An unexpected error occurred." });
        }
    }
}

