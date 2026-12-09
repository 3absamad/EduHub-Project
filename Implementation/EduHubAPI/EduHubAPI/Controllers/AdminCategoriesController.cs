
using EduHub.Application.Abstractions;
using EduHub.Application.Common.DTOs.CategoryDtos;
using EduHub.Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EduHubAPI.Controllers
{
    /// <summary>
    /// Provides admin endpoints for managing categories and subcategories.
    /// </summary>
    [ApiController]
    [Route("api/admin/categories")]
    [Authorize(Roles = Roles.Admin)]
    public class AdminCategoriesController : ControllerBase
    {
        private readonly ICategoryService _categoryService;

        /// <summary>
        /// Initializes a new instance of the AdminCategoriesController.
        /// </summary>
        public AdminCategoriesController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        /// <summary>
        /// Creates a new category.
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> CreateCategory(
            CreateCategoryDto dto,
            CancellationToken ct)
        {
            try
            {
                var id = await _categoryService.CreateCategoryAsync(dto, ct);
                return Ok(new { Id = id });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { Message = ex.Message });
            }
        }

        /// <summary>
        /// Updates an existing category.
        /// </summary>
        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateCategory(
            int id,
            UpdateCategoryDto dto,
            CancellationToken ct)
        {
            try
            {
                await _categoryService.UpdateCategoryAsync(id, dto, ct);
                return NoContent();
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { Message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { Message = ex.Message });
            }
        }

        /// <summary>
        /// Deletes an existing category.
        /// </summary>
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteCategory(
            int id,
            CancellationToken ct)
        {
            try
            {
                await _categoryService.DeleteCategoryAsync(id, ct);
                return NoContent();
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { Message = ex.Message });
            }
        }

        /// <summary>
        /// Creates a subcategory under the specified category.
        /// </summary>
        [HttpPost("{id:int}/subcategories")]
        public async Task<IActionResult> CreateSubCategory(
            int id,
            CreateSubCategoryDto dto,
            CancellationToken ct)
        {
            try
            {
                var subCategoryId =
                    await _categoryService.CreateSubCategoryAsync(id, dto, ct);

                return Ok(new { Id = subCategoryId });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { Message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { Message = ex.Message });
            }
        }

        /// <summary>
        /// Updates an existing subcategory.
        /// </summary>
        [HttpPut("~/api/admin/subcategories/{id:int}")]
        public async Task<IActionResult> UpdateSubCategory(
            int id,
            UpdateSubCategoryDto dto,
            CancellationToken ct)
        {
            try
            {
                await _categoryService.UpdateSubCategoryAsync(id, dto, ct);
                return NoContent();
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { Message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { Message = ex.Message });
            }
        }

        /// <summary>
        /// Deletes an existing subcategory.
        /// </summary>
        [HttpDelete("~/api/admin/subcategories/{id:int}")]
        public async Task<IActionResult> DeleteSubCategory(
            int id,
            CancellationToken ct)
        {
            try
            {
                await _categoryService.DeleteSubCategoryAsync(id, ct);
                return NoContent();
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { Message = ex.Message });
            }
        }
    }
}
