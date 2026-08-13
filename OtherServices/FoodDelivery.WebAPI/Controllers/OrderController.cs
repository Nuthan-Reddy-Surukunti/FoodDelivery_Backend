using System.Security.Claims;
using FoodDelivery.Application.DTOs.Order;
using FoodDelivery.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FoodDelivery.WebAPI.Controllers;

[ApiController]
[Route("api/orders")]
public class OrderController : ControllerBase
{
    private readonly IOrderService _orderService;

    public OrderController(IOrderService orderService)
    {
        _orderService = orderService ?? throw new ArgumentNullException(nameof(orderService));
    }

    [HttpPost]
    [Authorize(Roles = "Customer")]
    public async Task<IActionResult> CreateOrder(
        [FromBody] CreateOrderRequest request,
        CancellationToken cancellationToken)
    {
        var userId = GetUserId();
        if (userId == Guid.Empty)
        {
            return Unauthorized();
        }

        try
        {
            var result = await _orderService.CreateOrderAsync(userId, request, cancellationToken);
            return CreatedAtAction(nameof(GetOrderById), new { orderId = result.OrderId }, result);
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
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet("my-orders")]
    [Authorize(Roles = "Customer")]
    public async Task<IActionResult> GetMyOrders(CancellationToken cancellationToken)
    {
        var userId = GetUserId();
        if (userId == Guid.Empty)
        {
            return Unauthorized();
        }

        var orders = await _orderService.GetCustomerOrdersAsync(userId, cancellationToken);
        return Ok(orders);
    }

    [HttpGet("{orderId:guid}")]
    [Authorize]
    public async Task<IActionResult> GetOrderById(
        Guid orderId,
        CancellationToken cancellationToken)
    {
        var userId = GetUserId();
        if (userId == Guid.Empty)
        {
            return Unauthorized();
        }

        var role = GetUserRole();

        try
        {
            var order = await _orderService.GetOrderByIdAsync(orderId, userId, role, cancellationToken);
            if (order == null)
            {
                return NotFound(new { message = $"Order with ID '{orderId}' was not found." });
            }

            return Ok(order);
        }
        catch (UnauthorizedAccessException ex)
        {
            return StatusCode(StatusCodes.Status403Forbidden, new { message = ex.Message });
        }
    }

    [HttpPut("{orderId:guid}/cancel")]
    [Authorize(Roles = "Customer")]
    public async Task<IActionResult> CancelOrder(
        Guid orderId,
        CancellationToken cancellationToken)
    {
        var userId = GetUserId();
        if (userId == Guid.Empty)
        {
            return Unauthorized();
        }

        try
        {
            var request = new UpdateOrderStatusRequest { Status = Domain.Enums.OrderStatus.Cancelled };
            var result = await _orderService.UpdateOrderStatusAsync(orderId, userId, "Customer", request, cancellationToken);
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

    [HttpGet("/api/restaurants/{restaurantId:guid}/orders")]
    [Authorize(Roles = "RestaurantOwner")]
    public async Task<IActionResult> GetRestaurantOrders(
        Guid restaurantId,
        CancellationToken cancellationToken)
    {
        var ownerId = GetUserId();
        if (ownerId == Guid.Empty)
        {
            return Unauthorized();
        }

        try
        {
            var orders = await _orderService.GetRestaurantOrdersAsync(restaurantId, ownerId, cancellationToken);
            return Ok(orders);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (UnauthorizedAccessException ex)
        {
            return StatusCode(StatusCodes.Status403Forbidden, new { message = ex.Message });
        }
    }

    [HttpPut("{orderId:guid}/status")]
    [Authorize(Roles = "RestaurantOwner,DeliveryPartner,Admin")]
    public async Task<IActionResult> UpdateOrderStatus(
        Guid orderId,
        [FromBody] UpdateOrderStatusRequest request,
        CancellationToken cancellationToken)
    {
        var userId = GetUserId();
        if (userId == Guid.Empty)
        {
            return Unauthorized();
        }

        var role = GetUserRole();

        try
        {
            var result = await _orderService.UpdateOrderStatusAsync(orderId, userId, role, request, cancellationToken);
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

    [HttpPost("{orderId:guid}/claim")]
    [Authorize(Roles = "DeliveryPartner")]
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

    [HttpPut("{orderId:guid}/delivery/accept")]
    [Authorize(Roles = "DeliveryPartner")]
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

    [HttpPut("{orderId:guid}/delivery/pickup")]
    [Authorize(Roles = "DeliveryPartner")]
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

    [HttpPut("{orderId:guid}/delivery/out-for-delivery")]
    [Authorize(Roles = "DeliveryPartner")]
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

    [HttpPut("{orderId:guid}/delivery/complete")]
    [Authorize(Roles = "DeliveryPartner")]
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

    private string GetUserRole()
    {
        return User.FindFirstValue(ClaimTypes.Role) ?? string.Empty;
    }
}
