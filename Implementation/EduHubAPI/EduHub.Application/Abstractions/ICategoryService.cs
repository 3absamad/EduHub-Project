
using EduHub.Application.Common.DTOs.CategoryDtos;

namespace EduHub.Application.Abstractions
{
    public interface ICategoryService
    {
        // Categories
        Task<IReadOnlyList<CategoryDto>> GetAllCategoriesAsync(CancellationToken ct = default);
        Task<CategoryDto> GetCategoryByIdAsync(int categoryId, CancellationToken ct = default);
        Task<int> CreateCategoryAsync(CreateCategoryDto dto, CancellationToken ct = default);
        Task UpdateCategoryAsync(int categoryId, UpdateCategoryDto dto, CancellationToken ct = default);
        Task DeleteCategoryAsync(int categoryId, CancellationToken ct = default);

        // Subcategories
        Task<int> CreateSubCategoryAsync(int categoryId, CreateSubCategoryDto dto, CancellationToken ct = default);
        Task UpdateSubCategoryAsync(int subCategoryId, UpdateSubCategoryDto dto, CancellationToken ct = default);
        Task DeleteSubCategoryAsync(int subCategoryId, CancellationToken ct = default);
    }
}
