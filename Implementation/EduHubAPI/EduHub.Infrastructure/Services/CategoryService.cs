
using EduHub.Application.Abstractions;
using EduHub.Application.Common;
using EduHub.Application.Common.DTOs.CategoryDtos;
using EduHub.Application.Persistence;
using EduHub.Domain.Entities.CourseManagment;
using Microsoft.EntityFrameworkCore;

namespace EduHub.Infrastructure.Services
{
    /// <summary>Manages course categories and subcategories.</summary>
    public class CategoryService : ICategoryService
    {
        private readonly IUnitOfWork _unitOfWork;

        /// <summary>Initializes the category service.</summary>
        /// <param name="unitOfWork">The unit-of-work instance.</param>
        public CategoryService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        // Get all categories with their subcategories
        /// <inheritdoc />
        public async Task<IReadOnlyList<CategoryDto>> GetAllCategoriesAsync(
            CancellationToken ct = default)
        {
            return await _unitOfWork.Repository<Category>()
                .Query()
                .Include(c => c.SubCategories)
                .OrderBy(c => c.Name)
                .Select(c => new CategoryDto
                {
                    Id = c.Id,
                    Name = c.Name,
                    Description = c.Description,
                    SubCategories = c.SubCategories.Select(s => new SubCategoryDto
                    {
                        Id = s.Id,
                        Name = s.Name,
                        CategoryId = s.CategoryId
                    }).ToList()
                })
                .ToListAsync(ct);
        }

        // Get category by ID
        /// <inheritdoc />
        public async Task<CategoryDto> GetCategoryByIdAsync(
            int categoryId,
            CancellationToken ct = default)
        {
            var category = await _unitOfWork.Repository<Category>()
                .Query()
                .Include(c => c.SubCategories)
                .FirstOrDefaultAsync(c => c.Id == categoryId, ct);

            if (category == null)
                throw new KeyNotFoundException(
                    CategoryErrors.CategoryNotFound.Message);

            return new CategoryDto
            {
                Id = category.Id,
                Name = category.Name,
                Description = category.Description,
                SubCategories = category.SubCategories.Select(s => new SubCategoryDto
                {
                    Id = s.Id,
                    Name = s.Name,
                    CategoryId = s.CategoryId
                }).ToList()
            };
        }

        // Create category
        /// <inheritdoc />
        public async Task<int> CreateCategoryAsync(
            CreateCategoryDto dto,
            CancellationToken ct = default)
        {
            string name = dto.Name.Trim();

            bool duplicate = await _unitOfWork.Repository<Category>()
                .Query()
                .AnyAsync(
                    c => c.Name.ToLower() == name.ToLower(),
                    ct);

            if (duplicate)
                throw new InvalidOperationException(
                    CategoryErrors.DuplicateCategoryName.Message);

            var category = new Category
            {
                Name = name,
                Description = dto.Description?.Trim()
            };

            await _unitOfWork.Repository<Category>().AddAsync(category, ct);
            await _unitOfWork.SaveChangesAsync(ct);

            return category.Id;
        }

        // Update category
        /// <inheritdoc />
        public async Task UpdateCategoryAsync(
            int categoryId,
            UpdateCategoryDto dto,
            CancellationToken ct = default)
        {
            var category = await _unitOfWork.Repository<Category>()
                .GetByIdAsync(categoryId, ct);

            if (category == null)
                throw new KeyNotFoundException(
                    CategoryErrors.CategoryNotFound.Message);

            string name = dto.Name.Trim();

            bool duplicate = await _unitOfWork.Repository<Category>()
                .Query()
                .AnyAsync(
                    c => c.Id != categoryId &&
                         c.Name.ToLower() == name.ToLower(),
                    ct);

            if (duplicate)
                throw new InvalidOperationException(
                    CategoryErrors.DuplicateCategoryName.Message);

            category.Name = name;
            category.Description = dto.Description?.Trim();

            _unitOfWork.Repository<Category>().Update(category);
            await _unitOfWork.SaveChangesAsync(ct);
        }

        // Delete category
        /// <inheritdoc />
        public async Task DeleteCategoryAsync(
            int categoryId,
            CancellationToken ct = default)
        {
            var category = await _unitOfWork.Repository<Category>()
                .GetByIdAsync(categoryId, ct);

            if (category == null)
                throw new KeyNotFoundException(
                    CategoryErrors.CategoryNotFound.Message);

            _unitOfWork.Repository<Category>().Remove(category);
            await _unitOfWork.SaveChangesAsync(ct);
        }

        // Create subcategory
        /// <inheritdoc />
        public async Task<int> CreateSubCategoryAsync(
            int categoryId,
            CreateSubCategoryDto dto,
            CancellationToken ct = default)
        {
            bool categoryExists = await _unitOfWork.Repository<Category>()
                .Query()
                .AnyAsync(c => c.Id == categoryId, ct);

            if (!categoryExists)
                throw new KeyNotFoundException(
                    CategoryErrors.CategoryNotFound.Message);

            string name = dto.Name.Trim();

            bool duplicate = await _unitOfWork.Repository<SubCategory>()
                .Query()
                .AnyAsync(
                    s => s.CategoryId == categoryId &&
                         s.Name.ToLower() == name.ToLower(),
                    ct);

            if (duplicate)
                throw new InvalidOperationException(
                    CategoryErrors.DuplicateSubCategoryName.Message);

            var subCategory = new SubCategory
            {
                Name = name,
                CategoryId = categoryId
            };

            await _unitOfWork.Repository<SubCategory>()
                .AddAsync(subCategory, ct);

            await _unitOfWork.SaveChangesAsync(ct);

            return subCategory.Id;
        }

        // Update subcategory
        /// <inheritdoc />
        public async Task UpdateSubCategoryAsync(
            int subCategoryId,
            UpdateSubCategoryDto dto,
            CancellationToken ct = default)
        {
            var subCategory = await _unitOfWork.Repository<SubCategory>()
                .GetByIdAsync(subCategoryId, ct);

            if (subCategory == null)
                throw new KeyNotFoundException(
                    CategoryErrors.SubCategoryNotFound.Message);

            string name = dto.Name.Trim();

            bool duplicate = await _unitOfWork.Repository<SubCategory>()
                .Query()
                .AnyAsync(
                    s => s.Id != subCategoryId &&
                         s.CategoryId == subCategory.CategoryId &&
                         s.Name.ToLower() == name.ToLower(),
                    ct);

            if (duplicate)
                throw new InvalidOperationException(
                    CategoryErrors.DuplicateSubCategoryName.Message);

            subCategory.Name = name;

            _unitOfWork.Repository<SubCategory>().Update(subCategory);
            await _unitOfWork.SaveChangesAsync(ct);
        }

        // Delete subcategory
        /// <inheritdoc />
        public async Task DeleteSubCategoryAsync(
            int subCategoryId,
            CancellationToken ct = default)
        {
            var subCategory = await _unitOfWork.Repository<SubCategory>()
                .GetByIdAsync(subCategoryId, ct);

            if (subCategory == null)
                throw new KeyNotFoundException(
                    CategoryErrors.SubCategoryNotFound.Message);

            _unitOfWork.Repository<SubCategory>().Remove(subCategory);
            await _unitOfWork.SaveChangesAsync(ct);
        }
    }
}
