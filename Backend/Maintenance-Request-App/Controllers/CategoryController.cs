using Maintenance_Request_App.BusinessLayer.Interfaces;
using Maintenance_Request_App.DTOs;
using Maintenance_Request_App.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Maintenance_Request_App.Controllers
{
    [Route("api/categories")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly ICategoryService _categoryService;

        public CategoryController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        [HttpGet]
        [Authorize(Roles = "admin,resident")] //  Secure & Role-based: Admin and Resident
        public async Task<IActionResult> GetAllCategories()
        {
            try
            {
                var categories = await _categoryService.GetAllCategories();

                if (categories == null || categories.Count == 0)
                    return NotFound("No categories found.");

                return Ok(categories);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GET /api/categories: {ex.Message}");
                return StatusCode(500, "Internal server error.");
            }
        }

        [HttpPost]
        [Authorize(Roles = "admin")] //  Secure & Role-based: Admin Only
        public async Task<IActionResult> CreateCategory([FromBody] CategoryRequestDto categoryDto)
        {
            try
            {
                var createdCategory = await _categoryService.CreateCategory(categoryDto);

                if (createdCategory == null)
                    return BadRequest("Failed to create category or name already exists.");

                return CreatedAtAction(nameof(CreateCategory), new { id = createdCategory.Id }, createdCategory);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in POST /api/categories: {ex.Message}");
                return StatusCode(500, "Internal server error.");
            }
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "admin")] //  Secure & Role-based: Admin Only
        public async Task<IActionResult> UpdateCategory(int id, [FromBody] CategoryUpdateDto categoryDto)
        {
            try
            {
                var updatedCategory = await _categoryService.UpdateCategory(id, categoryDto);

                if (updatedCategory == null)
                    return NotFound("Category not found or update failed.");

                return Ok(updatedCategory);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in PUT /api/categories/{id}: {ex.Message}");
                return StatusCode(500, "Internal server error.");
            }
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "admin")] //  Secure & Role-based: Admin Only
        public async Task<IActionResult> DeleteCategory(int id)
        {
            try
            {
                var success = await _categoryService.DeleteCategory(id);

                if (!success)
                    return NotFound("Category not found or failed to delete.");

                return NoContent(); //  Return 204 No Content on successful delete
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in DELETE /api/categories/{id}: {ex.Message}");
                return StatusCode(500, "Internal server error.");
            }
        }
    }
}
