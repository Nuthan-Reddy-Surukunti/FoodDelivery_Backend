using System.Security.Claims;
using FoodDelivery.Application.DTOs.Payment;
using FoodDelivery.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FoodDelivery.WebAPI.Controllers;

[ApiController]
[Route("api/payments")]
public class PaymentController : ControllerBase
{
    private readonly IPaymentService _paymentService;

    public PaymentController(IPaymentService paymentService)
    {
        _paymentService = paymentService ?? throw new ArgumentNullException(nameof(paymentService));
    }

    [HttpGet("{orderId:guid}")]
    [Authorize(Roles = "Customer,Admin")]
    public async Task<IActionResult> GetPaymentByOrderId(
        Guid orderId,
        CancellationToken cancellationToken)
    {
        var currentUserId = GetUserId();
        if (currentUserId == Guid.Empty)
        {
            return Unauthorized();
        }

        var userRole = GetUserRole();

        try
        {
            var result = await _paymentService.GetPaymentByOrderIdAsync(orderId, currentUserId, userRole, cancellationToken);
            if (result == null)
            {
                return NotFound(new { message = $"Payment for Order ID '{orderId}' was not found." });
            }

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
        catch (Exception ex)
        {
            return StatusCode(
                StatusCodes.Status500InternalServerError,
                new { message = "An unexpected error occurred." });
        }
    }

    [HttpPut("{orderId:guid}/status")]
    [Authorize(Roles = "Customer,Admin")]
    public async Task<IActionResult> UpdatePaymentStatus(
        Guid orderId,
        [FromBody] UpdatePaymentStatusRequest request,
        CancellationToken cancellationToken)
    {
        var currentUserId = GetUserId();
        if (currentUserId == Guid.Empty)
        {
            return Unauthorized();
        }

        var userRole = GetUserRole();

        try
        {
            var result = await _paymentService.UpdatePaymentStatusAsync(orderId, request, currentUserId, userRole, cancellationToken);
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

    private string GetUserRole()
    {
        return User.FindFirstValue(ClaimTypes.Role) ?? string.Empty;
    }
}
