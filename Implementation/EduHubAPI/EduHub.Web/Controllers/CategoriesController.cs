
using EduHub.Application.Common.DTOs.CategoryDtos;
using EduHub.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EduHub.Web.Controllers;

/// <summary>Handles administrator category and subcategory management pages.</summary>
[Authorize(Roles = "Admin")]
public class CategoriesController : Controller
{
    private readonly ApiClientCategories _categoriesApi;

    /// <summary>Initializes a new instance of <see cref="CategoriesController"/>.</summary>
    /// <param name="categoriesApi">The categories API client.</param>
    public CategoriesController(ApiClientCategories categoriesApi)
    {
        _categoriesApi = categoriesApi;
    }

    /// <summary>Displays the categories and subcategories management page.</summary>
    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken ct)
    {
        try
        {
            var categories = await _categoriesApi.GetCategoriesAsync(ct);
            return View("~/Views/Admin/Categories.cshtml", categories);
        }
        catch (HttpRequestException)
        {
            TempData["Error"] = "Unable to connect to the API. Please try again.";
            return View("~/Views/Admin/Categories.cshtml",
                Array.Empty<CategoryDto>());
        }
    }

    /// <summary>Creates a new category.</summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        CreateCategoryDto dto,
        CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            TempData["Error"] = "Please enter valid category information.";
            return RedirectToAction(nameof(Index));
        }

        try
        {
            await _categoriesApi.CreateCategoryAsync(dto, ct);
            TempData["Success"] = "Category created successfully.";
        }
        catch (HttpRequestException)
        {
            TempData["Error"] = "Unable to create category. Please try again.";
        }

        return RedirectToAction(nameof(Index));
    }

    /// <summary>Updates an existing category.</summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int id,
        UpdateCategoryDto dto,
        CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            TempData["Error"] = "Please enter valid category information.";
            return RedirectToAction(nameof(Index));
        }

        try
        {
            await _categoriesApi.UpdateCategoryAsync(id, dto, ct);
            TempData["Success"] = "Category updated successfully.";
        }
        catch (HttpRequestException)
        {
            TempData["Error"] = "Unable to update category. Please try again.";
        }

        return RedirectToAction(nameof(Index));
    }

    /// <summary>Deletes a category.</summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(
        int id,
        CancellationToken ct)
    {
        try
        {
            await _categoriesApi.DeleteCategoryAsync(id, ct);
            TempData["Success"] = "Category deleted successfully.";
        }
        catch (HttpRequestException)
        {
            TempData["Error"] = "Unable to delete category. Please try again.";
        }

        return RedirectToAction(nameof(Index));
    }

    /// <summary>Creates a subcategory under an existing category.</summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateSubCategory(
        int categoryId,
        CreateSubCategoryDto dto,
        CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            TempData["Error"] = "Please enter valid subcategory information.";
            return RedirectToAction(nameof(Index));
        }

        try
        {
            await _categoriesApi.CreateSubCategoryAsync(categoryId, dto, ct);
            TempData["Success"] = "Subcategory created successfully.";
        }
        catch (HttpRequestException)
        {
            TempData["Error"] = "Unable to create subcategory. Please try again.";
        }

        return RedirectToAction(nameof(Index));
    }

    /// <summary>Updates an existing subcategory.</summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditSubCategory(
        int id,
        UpdateSubCategoryDto dto,
        CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            TempData["Error"] = "Please enter valid subcategory information.";
            return RedirectToAction(nameof(Index));
        }

        try
        {
            await _categoriesApi.UpdateSubCategoryAsync(id, dto, ct);
            TempData["Success"] = "Subcategory updated successfully.";
        }
        catch (HttpRequestException)
        {
            TempData["Error"] = "Unable to update subcategory. Please try again.";
        }

        return RedirectToAction(nameof(Index));
    }

    /// <summary>Deletes a subcategory.</summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteSubCategory(
        int id,
        CancellationToken ct)
    {
        try
        {
            await _categoriesApi.DeleteSubCategoryAsync(id, ct);
            TempData["Success"] = "Subcategory deleted successfully.";
        }
        catch (HttpRequestException)
        {
            TempData["Error"] = "Unable to delete subcategory. Please try again.";
        }

        return RedirectToAction(nameof(Index));
    }
}
