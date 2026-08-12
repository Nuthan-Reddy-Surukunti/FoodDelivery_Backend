using FoodDelivery.Application.DTOs.MenuItem;
using FoodDelivery.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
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
    }

    [HttpGet("menu-items/{menuItemId:guid}")]
    public async Task<IActionResult> GetMenuItemById(
        Guid menuItemId,
        CancellationToken cancellationToken)
    {
        var menuItem = await _menuItemService.GetMenuItemByIdAsync(menuItemId, cancellationToken);
        if (menuItem == null)
        {
            return NotFound();
        }

        return Ok(menuItem);
    }

    [HttpPut("menu-items/{menuItemId:guid}")]
    [HttpPut("categories/{categoryId:guid}/menu-items/{menuItemId:guid}")]
    [Authorize(Roles = "RestaurantOwner")]
    public async Task<IActionResult> UpdateMenuItem(
        Guid menuItemId,
        [FromBody] MenuItemRequest request,
        Guid categoryId = default,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var result = await _menuItemService.UpdateMenuItemAsync(menuItemId, categoryId, request, cancellationToken);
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

    [HttpDelete("menu-items/{menuItemId:guid}")]
    [HttpDelete("categories/{categoryId:guid}/menu-items/{menuItemId:guid}")]
    [Authorize(Roles = "RestaurantOwner")]
    public async Task<IActionResult> DeleteMenuItem(
        Guid menuItemId,
        Guid categoryId = default,
        CancellationToken cancellationToken = default)
    {
        try
        {
            await _menuItemService.DeleteMenuItemAsync(menuItemId, categoryId, cancellationToken);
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
    }
}
