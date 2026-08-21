using AuthService.Application.DTOs;
using AuthService.Application.Interfaces;
using AuthService.Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AuthService.API.Controllers;

[ApiController]
[Route("api/internal/users")]
[Authorize(Roles = Roles.Admin)]
public class AdminController : ControllerBase
{
    private readonly IUserRoleService _userRoleService;

    public AdminController(IUserRoleService userRoleService)
    {
        _userRoleService = userRoleService ?? throw new ArgumentNullException(nameof(userRoleService));
    }

    /// <summary>
    /// Internal endpoint to update user role based on business ApplicationType.
    /// Allowed applicationType values: Restaurant, Delivery.
    /// </summary>
    [HttpPut("{userId:guid}/role")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ChangeUserRole(
        Guid userId,
        [FromBody] ChangeUserRoleRequest request)
    {
        if (request == null || string.IsNullOrWhiteSpace(request.ApplicationType))
        {
            return BadRequest(new { message = "ApplicationType is required." });
        }

        try
        {
            await _userRoleService.ChangeUserRoleAsync(userId, request.ApplicationType);
            return Ok(new { message = "User role updated successfully." });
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
        catch (Exception ex)
        {
            return StatusCode(
                StatusCodes.Status500InternalServerError,
                new { message = "An unexpected error occurred." });
        }
    }
}
