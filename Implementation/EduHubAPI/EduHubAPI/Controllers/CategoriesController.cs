
using EduHub.Application.Abstractions;
using Microsoft.AspNetCore.Mvc;

namespace EduHubAPI.Controllers
{
    /// <summary>
    /// Provides public endpoints for retrieving categories and subcategories.
    /// </summary>
    [ApiController]
    [Route("api/categories")]
    public class CategoriesController : ControllerBase
    {
        private readonly ICategoryService _categoryService;

        /// <summary>
        /// Initializes a new instance of the CategoriesController.
        /// </summary>
        /// <param name="categoryService">The category service.</param>
        public CategoriesController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        /// <summary>
        /// Retrieves all categories with their subcategories.
        /// </summary>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>List of categories.</returns>
        [HttpGet]
        public async Task<IActionResult> GetAllCategories(
            CancellationToken ct)
        {
            var categories = await _categoryService.GetAllCategoriesAsync(ct);

            return Ok(categories);
        }

        /// <summary>
        /// Retrieves a category by its ID.
        /// </summary>
        /// <param name="id">The category ID.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>The requested category.</returns>
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetCategoryById(
            int id,
            CancellationToken ct)
        {
            try
            {
                var category = await _categoryService.GetCategoryByIdAsync(
                    id, ct);

                return Ok(category);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { Message = ex.Message });
            }
        }
    }
}
