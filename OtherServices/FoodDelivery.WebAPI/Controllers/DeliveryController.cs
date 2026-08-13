using System.Security.Claims;
using FoodDelivery.Application.Interfaces.Services;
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
        var orders = await _orderService.GetAvailableOrdersForDeliveryAsync(cancellationToken);
        return Ok(orders);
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
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("{orderId:guid}/accept")]
    public async Task<IActionResult> AcceptDelivery(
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
            var result = await _orderService.AcceptDeliveryAsync(orderId, deliveryAgentId, cancellationToken);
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
    }

    [HttpPut("{orderId:guid}/pickup")]
    public async Task<IActionResult> PickupOrder(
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
            var result = await _orderService.PickupOrderAsync(orderId, deliveryAgentId, cancellationToken);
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
    }

    [HttpPut("{orderId:guid}/out-for-delivery")]
    public async Task<IActionResult> MarkOutForDelivery(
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
            var result = await _orderService.MarkOutForDeliveryAsync(orderId, deliveryAgentId, cancellationToken);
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
    }

    [HttpPut("{orderId:guid}/complete")]
    public async Task<IActionResult> CompleteDelivery(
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
            var result = await _orderService.CompleteDeliveryAsync(orderId, deliveryAgentId, cancellationToken);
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
