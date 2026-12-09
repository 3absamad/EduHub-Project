
using EduHub.Application.Common.DTOs.CategoryDtos;

namespace EduHub.Application.Abstractions
{
    /// <summary>
    /// Manages course categories and their subcategories.
    /// </summary>
    public interface ICategoryService
    {
        // Categories
        /// <summary>Gets all course categories.</summary>
        Task<IReadOnlyList<CategoryDto>> GetAllCategoriesAsync(CancellationToken ct = default);
        /// <summary>Gets a category by its identifier.</summary>
        Task<CategoryDto> GetCategoryByIdAsync(int categoryId, CancellationToken ct = default);
        /// <summary>Creates a course category.</summary>
        Task<int> CreateCategoryAsync(CreateCategoryDto dto, CancellationToken ct = default);
        /// <summary>Updates a course category.</summary>
        Task UpdateCategoryAsync(int categoryId, UpdateCategoryDto dto, CancellationToken ct = default);
        /// <summary>Deletes a course category.</summary>
        Task DeleteCategoryAsync(int categoryId, CancellationToken ct = default);

        // Subcategories
        /// <summary>Creates a subcategory under a category.</summary>
        Task<int> CreateSubCategoryAsync(int categoryId, CreateSubCategoryDto dto, CancellationToken ct = default);
        /// <summary>Updates a subcategory.</summary>
        Task UpdateSubCategoryAsync(int subCategoryId, UpdateSubCategoryDto dto, CancellationToken ct = default);
        /// <summary>Deletes a subcategory.</summary>
        Task DeleteSubCategoryAsync(int subCategoryId, CancellationToken ct = default);
    }
}
