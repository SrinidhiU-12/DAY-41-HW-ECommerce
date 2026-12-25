
using ECommerce.Application.DTOs.Categories;
using ECommerce.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoriesController : ControllerBase
{
    private readonly ICategoryService _categoryService;
    private readonly ILogger<CategoriesController> _logger;

    public CategoriesController(
        ICategoryService categoryService,
        ILogger<CategoriesController> logger)
    {
        _categoryService = categoryService;
        _logger = logger;
    }

    // GET: api/categories
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        _logger.LogInformation("Fetching all categories.");

        var categories = await _categoryService.GetAllAsync();

        _logger.LogInformation("Successfully fetched all categories.");

        return Ok(categories);
    }

    // GET: api/categories/1
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var category = await _categoryService.GetByIdAsync(id);

        if (category == null)
        {
            _logger.LogWarning("Category {CategoryId} not found.", id);

            return NotFound(new { message = "Category not found." });
        }

        _logger.LogInformation("Successfully retrieved category {CategoryId}.", id);

        return Ok(category);
    }

    // POST: api/categories
    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> Create(CreateCategoryDto dto)
    {
        try
        {
            var category = await _categoryService.CreateAsync(dto);

            _logger.LogInformation(
                "Category {CategoryId} created successfully.",
                category.CategoryId);

            return CreatedAtAction(
                nameof(GetById),
                new { id = category.CategoryId },
                category);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Category creation failed due to an invalid operation.");

            return Conflict(new { message = ex.Message });
        }
    }

    // PUT: api/categories/1
    [Authorize(Roles = "Admin")]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UpdateCategoryDto dto)
    {
        try
        {
            var category = await _categoryService.UpdateAsync(id, dto);

            if (category == null)
            {
                _logger.LogWarning("Category {CategoryId} not found for update.", id);

                return NotFound(new { message = "Category not found." });
            }

            _logger.LogInformation("Category {CategoryId} updated successfully.", id);

            return Ok(category);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(
                ex,
                "Category {CategoryId} update failed due to an invalid operation.",
                id);

            return Conflict(new { message = ex.Message });
        }
    }

    // DELETE: api/categories/1
    [Authorize(Roles = "Admin")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            var deleted = await _categoryService.DeleteAsync(id);

            if (!deleted)
            {
                _logger.LogWarning("Category {CategoryId} not found for deletion.", id);

                return NotFound(new { message = "Category not found." });
            }

            _logger.LogInformation("Category {CategoryId} deleted successfully.", id);

            return NoContent();
        }
        catch (DbUpdateException ex)
        {
            _logger.LogWarning(
                ex,
                "Cannot delete category {CategoryId} because related database records exist.",
                id);

            return Conflict(new
            {
                message = "Cannot delete this category because products are associated with it."
            });
        }
    }
}
