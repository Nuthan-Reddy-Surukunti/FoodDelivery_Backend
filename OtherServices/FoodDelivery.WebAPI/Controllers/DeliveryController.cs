using System.Security.Claims;
using FoodDelivery.Application.DTOs.Delivery;
using FoodDelivery.Application.Interfaces.Services;
using FoodDelivery.Domain.Exceptions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FoodDelivery.WebAPI.Controllers;

[ApiController]
[Route("api/delivery")]
[Authorize(Roles = "DeliveryPartner")]
public class DeliveryController : ControllerBase
{
    private readonly IOrderService _orderService;

    public DeliveryController(IOrderService orderService)
    {
        _orderService = orderService ?? throw new ArgumentNullException(nameof(orderService));
    }

    [HttpGet("available-orders")]
    public async Task<IActionResult> GetAvailableOrders(CancellationToken cancellationToken)
    {
        try
        {
            var orders = await _orderService.GetAvailableOrdersForDeliveryAsync(cancellationToken);
            return Ok(orders);
        }
        catch (Exception ex)
        {
            return StatusCode(
                StatusCodes.Status500InternalServerError,
                new { message = "An unexpected error occurred." });
        }
    }

    [HttpPost("{orderId:guid}/claim")]
    public async Task<IActionResult> ClaimDelivery(
        Guid orderId,
        CancellationToken cancellationToken)
    {
        var deliveryAgentId = GetUserId();
        if (deliveryAgentId == Guid.Empty)
        {
            return Unauthorized();
        }

        try
        {
            var result = await _orderService.ClaimDeliveryAsync(orderId, deliveryAgentId, cancellationToken);
            return Ok(result);
        }
        catch (OrderAlreadyClaimedException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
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

    [HttpPut("{orderId:guid}/status")]
    public async Task<IActionResult> UpdateDeliveryStatus(
        Guid orderId,
        [FromBody] FoodDelivery.Application.DTOs.Delivery.UpdateDeliveryStatusRequest request,
        CancellationToken cancellationToken)
    {
        var deliveryAgentId = GetUserId();
        if (deliveryAgentId == Guid.Empty)
        {
            return Unauthorized();
        }

        try
        {
            var result = await _orderService.UpdateDeliveryStatusAsync(orderId, deliveryAgentId, request, cancellationToken);
            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (UnauthorizedAccessException ex)
        {
            return StatusCode(StatusCodes.Status403Forbidden, new { message = ex.Message });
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

    private Guid GetUserId()
    {
        var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!string.IsNullOrEmpty(userIdClaim) && Guid.TryParse(userIdClaim, out var userId))
        {
            return userId;
        }

        return Guid.Empty;
    }
}
