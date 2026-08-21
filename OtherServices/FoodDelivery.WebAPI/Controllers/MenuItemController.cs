using FoodDelivery.Application.DTOs.MenuItem;
using FoodDelivery.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FoodDelivery.WebAPI.Controllers;

[ApiController]
[Route("api")]
public class MenuItemController : ControllerBase
{
    private readonly IMenuItemService _menuItemService;

    public MenuItemController(IMenuItemService menuItemService)
    {
        _menuItemService = menuItemService ?? throw new ArgumentNullException(nameof(menuItemService));
    }

    [HttpPost("categories/{categoryId:guid}/menu-items")]
    [Authorize(Roles = "RestaurantOwner")]
    public async Task<IActionResult> CreateMenuItem(
        Guid categoryId,
        [FromBody] MenuItemRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var result = await _menuItemService.CreateMenuItemAsync(categoryId, request, cancellationToken);
            return CreatedAtAction(nameof(GetMenuItemById), new { menuItemId = result.MenuItemId }, result);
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

    [HttpGet("categories/{categoryId:guid}/menu-items")]
    public async Task<IActionResult> GetMenuItemsByCategory(
        Guid categoryId,
        CancellationToken cancellationToken)
    {
        try
        {
            var menuItems = await _menuItemService.GetMenuItemsByCategoryAsync(categoryId, cancellationToken);
            return Ok(menuItems);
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

    [HttpGet("menu-items/{menuItemId:guid}")]
    public async Task<IActionResult> GetMenuItemById(
        Guid menuItemId,
        CancellationToken cancellationToken)
    {
        try
        {
            var menuItem = await _menuItemService.GetMenuItemByIdAsync(menuItemId, cancellationToken);
            if (menuItem == null)
            {
                return NotFound();
            }

            return Ok(menuItem);
        }
        catch (Exception ex)
        {
            return StatusCode(
                StatusCodes.Status500InternalServerError,
                new { message = "An unexpected error occurred." });
        }
    }

    [HttpPut("menu-items/{menuItemId:guid}")]
    [Authorize(Roles = "RestaurantOwner")]
    public async Task<IActionResult> UpdateMenuItem(
        Guid menuItemId,
        [FromBody] MenuItemRequest request,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var result = await _menuItemService.UpdateMenuItemAsync(menuItemId, request, cancellationToken);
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
        catch (Exception ex)
        {
            return StatusCode(
                StatusCodes.Status500InternalServerError,
                new { message = "An unexpected error occurred." });
        }
    }

    [HttpDelete("menu-items/{menuItemId:guid}")]
    [Authorize(Roles = "RestaurantOwner")]
    public async Task<IActionResult> DeleteMenuItem(
        Guid menuItemId,
        CancellationToken cancellationToken = default)
    {
        try
        {
            await _menuItemService.DeleteMenuItemAsync(menuItemId, cancellationToken);
            return NoContent();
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
}

