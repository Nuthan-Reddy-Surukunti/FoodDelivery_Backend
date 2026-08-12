using FoodDelivery.Application.DTOs.Category;
using FoodDelivery.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FoodDelivery.WebAPI.Controllers;

[ApiController]
[Route("api")]
public class CategoryController : ControllerBase
{
    private readonly ICategoryService _categoryService;

    public CategoryController(ICategoryService categoryService)
    {
        _categoryService = categoryService ?? throw new ArgumentNullException(nameof(categoryService));
    }

    [HttpPost("restaurants/{restaurantId:guid}/categories")]
    [Authorize(Roles = "RestaurantOwner")]
    public async Task<IActionResult> CreateCategory(
        Guid restaurantId,
        [FromBody] CategoryRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var result = await _categoryService.CreateCategoryAsync(restaurantId, request, cancellationToken);
            return CreatedAtAction(nameof(GetCategoryById), new { categoryId = result.CategoryId }, result);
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

    [HttpGet("restaurants/{restaurantId:guid}/categories")]
    public async Task<IActionResult> GetCategoriesByRestaurant(
        Guid restaurantId,
        CancellationToken cancellationToken)
    {
        try
        {
            var categories = await _categoryService.GetCategoriesByRestaurantAsync(restaurantId, cancellationToken);
            return Ok(categories);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    [HttpGet("categories/{categoryId:guid}")]
    public async Task<IActionResult> GetCategoryById(
        Guid categoryId,
        CancellationToken cancellationToken)
    {
        var category = await _categoryService.GetCategoryByIdAsync(categoryId, cancellationToken);
        if (category == null)
        {
            return NotFound();
        }

        return Ok(category);
    }

    [HttpPut("categories/{categoryId:guid}")]
    [HttpPut("restaurants/{restaurantId:guid}/categories/{categoryId:guid}")]
    [Authorize(Roles = "RestaurantOwner")]
    public async Task<IActionResult> UpdateCategory(
        Guid categoryId,
        [FromBody] CategoryRequest request,
        Guid restaurantId = default,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var result = await _categoryService.UpdateCategoryAsync(categoryId, restaurantId, request, cancellationToken);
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

    [HttpDelete("categories/{categoryId:guid}")]
    [HttpDelete("restaurants/{restaurantId:guid}/categories/{categoryId:guid}")]
    [Authorize(Roles = "RestaurantOwner")]
    public async Task<IActionResult> DeleteCategory(
        Guid categoryId,
        Guid restaurantId = default,
        CancellationToken cancellationToken = default)
    {
        try
        {
            await _categoryService.DeleteCategoryAsync(categoryId, restaurantId, cancellationToken);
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
