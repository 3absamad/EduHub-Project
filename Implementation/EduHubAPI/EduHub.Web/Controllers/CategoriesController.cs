
using EduHub.Application.Common.DTOs.CategoryDtos;
using EduHub.Web.Services.ApiClient;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace EduHub.Web.Controllers
{
    public class CategoriesController : Controller
    {
        private readonly ApiClientCategories _categoriesApi;

        public CategoriesController(ApiClientCategories categoriesApi)
        {
            _categoriesApi = categoriesApi;
        }

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var token = HttpContext.Session.GetString("AccessToken");
            var roles = HttpContext.Session.GetString("UserRoles") ?? "";

            bool isAdmin = roles
                .Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Any(role => role.Trim() == "Admin");

            if (string.IsNullOrEmpty(token) || !isAdmin)
            {
                context.Result = RedirectToAction("Login", "Account");
                return;
            }

            base.OnActionExecuting(context);
        }

        // Display categories
        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var categories = await _categoriesApi.GetCategoriesAsync(ct);

            return View("~/Views/Admin/Categories.cshtml", categories);
        }

        // Create category
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            CreateCategoryDto dto,
            CancellationToken ct)
        {
            if (!ModelState.IsValid)
                return RedirectToAction(nameof(Index));

            await _categoriesApi.CreateCategoryAsync(dto, ct);

            TempData["Success"] = "Category created successfully.";

            return RedirectToAction(nameof(Index));
        }

        // Update category
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            UpdateCategoryDto dto,
            CancellationToken ct)
        {
            if (!ModelState.IsValid)
                return RedirectToAction(nameof(Index));

            await _categoriesApi.UpdateCategoryAsync(id, dto, ct);

            TempData["Success"] = "Category updated successfully.";

            return RedirectToAction(nameof(Index));
        }

        // Delete category
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(
            int id,
            CancellationToken ct)
        {
            await _categoriesApi.DeleteCategoryAsync(id, ct);

            TempData["Success"] = "Category deleted successfully.";

            return RedirectToAction(nameof(Index));
        }

        // Create subcategory
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateSubCategory(
            int categoryId,
            CreateSubCategoryDto dto,
            CancellationToken ct)
        {
            if (!ModelState.IsValid)
                return RedirectToAction(nameof(Index));

            await _categoriesApi.CreateSubCategoryAsync(categoryId, dto, ct);

            TempData["Success"] = "Subcategory created successfully.";

            return RedirectToAction(nameof(Index));
        }

        // Update subcategory
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditSubCategory(
            int id,
            UpdateSubCategoryDto dto,
            CancellationToken ct)
        {
            if (!ModelState.IsValid)
                return RedirectToAction(nameof(Index));

            await _categoriesApi.UpdateSubCategoryAsync(id, dto, ct);

            TempData["Success"] = "Subcategory updated successfully.";

            return RedirectToAction(nameof(Index));
        }

        // Delete subcategory
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteSubCategory(
            int id,
            CancellationToken ct)
        {
            await _categoriesApi.DeleteSubCategoryAsync(id, ct);

            TempData["Success"] = "Subcategory deleted successfully.";

            return RedirectToAction(nameof(Index));
        }
    }
}
