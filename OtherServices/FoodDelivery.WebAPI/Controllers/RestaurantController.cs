using System.Security.Claims;
using FoodDelivery.Application.DTOs.Restaurant;
using FoodDelivery.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FoodDelivery.WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RestaurantController : ControllerBase
{
    private readonly IRestaurantService _restaurantService;

    public RestaurantController(IRestaurantService restaurantService)
    {
        _restaurantService = restaurantService ?? throw new ArgumentNullException(nameof(restaurantService));
    }

    [HttpGet]
    public async Task<IActionResult> GetAllRestaurants(CancellationToken cancellationToken)
    {
        try
        {
            var restaurants = await _restaurantService.GetAllRestaurantsAsync(cancellationToken);
            return Ok(restaurants);
        }
        catch (Exception ex)
        {
            return StatusCode(
                StatusCodes.Status500InternalServerError,
                new { message = "An unexpected error occurred." });
        }
    }

    [HttpGet("{restaurantId:guid}")]
    public async Task<IActionResult> GetRestaurantById(Guid restaurantId, CancellationToken cancellationToken)
    {
        try
        {
            var restaurant = await _restaurantService.GetRestaurantByIdAsync(restaurantId, cancellationToken);
            if (restaurant == null)
            {
                return NotFound();
            }

            return Ok(restaurant);
        }
        catch (Exception ex)
        {
            return StatusCode(
                StatusCodes.Status500InternalServerError,
                new { message = "An unexpected error occurred." });
        }
    }

    [HttpPost]
    [Authorize(Roles = "RestaurantOwner")]
    public async Task<IActionResult> CreateRestaurant(
        [FromBody] CreateRestaurantRequest request,
        CancellationToken cancellationToken)
    {
        var ownerIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrEmpty(ownerIdClaim) || !Guid.TryParse(ownerIdClaim, out var ownerId))
        {
            return Unauthorized();
        }

        try
        {
            var result = await _restaurantService.CreateRestaurantAsync(ownerId, request, cancellationToken);
            return CreatedAtAction(nameof(GetRestaurantById), new { restaurantId = result.RestaurantId }, result);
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

    [HttpPut("{restaurantId:guid}")]
    [Authorize(Roles = "RestaurantOwner")]
    public async Task<IActionResult> UpdateRestaurant(
        Guid restaurantId,
        [FromBody] UpdateRestaurantRequest request,
        CancellationToken cancellationToken)
    {
        var ownerIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrEmpty(ownerIdClaim) || !Guid.TryParse(ownerIdClaim, out var ownerId))
        {
            return Unauthorized();
        }

        try
        {
            var result = await _restaurantService.UpdateRestaurantAsync(restaurantId, ownerId, request, cancellationToken);
            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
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
