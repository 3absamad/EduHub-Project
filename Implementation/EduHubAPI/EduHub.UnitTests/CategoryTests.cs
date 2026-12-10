
using EduHub.Application.Common.DTOs.CategoryDtos;
using EduHub.Infrastructure.Persistence;
using EduHub.Infrastructure.Services;
using EduHub.Domain.Entities.CourseManagment;
using Microsoft.EntityFrameworkCore;

namespace EduHub.UnitTests
{
    /// <summary>
    /// Unit tests for category and subcategory CRUD operations in <see cref="CategoryService"/>.
    /// </summary>
    public class CategoryTests
    {
        private static AppDbContext CreateDbContext()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            return new AppDbContext(options);
        }

        /// <summary>
        /// Verifies that creating a category persists it and returns its details.
        /// </summary>
        [Fact]
        public async Task CreateCategory_ShouldAddCategory()
        {
            await using var context = CreateDbContext();
            var service = new CategoryService(new UnitOfWork(context));

            var dto = new CreateCategoryDto
            {
                Name = "Programming",
                Description = "Programming Courses"
            };

            var id = await service.CreateCategoryAsync(dto);

            var category = await context.Categories.FindAsync(id);

            Assert.NotNull(category);
            Assert.Equal("Programming", category.Name);
            Assert.Equal("Programming Courses", category.Description);
        }

        /// <summary>
        /// Verifies that creating a category with a duplicate name is rejected.
        /// </summary>
        [Fact]
        public async Task CreateCategory_ShouldRejectDuplicateName()
        {
            await using var context = CreateDbContext();
            var service = new CategoryService(new UnitOfWork(context));

            await service.CreateCategoryAsync(new CreateCategoryDto
            {
                Name = "Programming"
            });

            var dto = new CreateCategoryDto
            {
                Name = "programming"
            };

            await Assert.ThrowsAsync<InvalidOperationException>(
                () => service.CreateCategoryAsync(dto));
        }

        /// <summary>
        /// Verifies that retrieving all categories returns every seeded or created category.
        /// </summary>
        [Fact]
        public async Task GetAllCategories_ShouldReturnCategories()
        {
            await using var context = CreateDbContext();
            var service = new CategoryService(new UnitOfWork(context));

            await service.CreateCategoryAsync(new CreateCategoryDto
            {
                Name = "Programming"
            });

            var result = await service.GetAllCategoriesAsync();

            Assert.Single(result);
            Assert.Equal("Programming", result[0].Name);
        }

        /// <summary>
        /// Verifies that updating a category changes its persisted properties.
        /// </summary>
        [Fact]
        public async Task UpdateCategory_ShouldChangeCategoryData()
        {
            await using var context = CreateDbContext();
            var service = new CategoryService(new UnitOfWork(context));

            var id = await service.CreateCategoryAsync(
                new CreateCategoryDto
                {
                    Name = "Programming"
                });

            await service.UpdateCategoryAsync(
                id,
                new UpdateCategoryDto
                {
                    Name = "Software Development",
                    Description = "Updated description"
                });

            var category = await context.Categories.FindAsync(id);

            Assert.NotNull(category);
            Assert.Equal("Software Development", category.Name);
            Assert.Equal("Updated description", category.Description);
        }

        /// <summary>
        /// Verifies that deleting a category removes it from persistence.
        /// </summary>
        [Fact]
        public async Task DeleteCategory_ShouldRemoveCategory()
        {
            await using var context = CreateDbContext();
            var service = new CategoryService(new UnitOfWork(context));

            var id = await service.CreateCategoryAsync(
                new CreateCategoryDto
                {
                    Name = "Programming"
                });

            await service.DeleteCategoryAsync(id);

            var category = await context.Categories.FindAsync(id);

            Assert.Null(category);
        }

        /// <summary>
        /// Verifies that creating a subcategory under an existing category persists it.
        /// </summary>
        [Fact]
        public async Task CreateSubCategory_ShouldAddSubCategory()
        {
            await using var context = CreateDbContext();
            var service = new CategoryService(new UnitOfWork(context));

            var categoryId = await service.CreateCategoryAsync(
                new CreateCategoryDto
                {
                    Name = "Programming"
                });

            var subCategoryId = await service.CreateSubCategoryAsync(
                categoryId,
                new CreateSubCategoryDto
                {
                    Name = "CSharp"
                });

            var subCategory =
                await context.SubCategories.FindAsync(subCategoryId);

            Assert.NotNull(subCategory);
            Assert.Equal("CSharp", subCategory.Name);
            Assert.Equal(categoryId, subCategory.CategoryId);
        }

        /// <summary>
        /// Verifies that creating a subcategory with a duplicate name within a category is rejected.
        /// </summary>
        [Fact]
        public async Task CreateSubCategory_ShouldRejectDuplicateName()
        {
            await using var context = CreateDbContext();
            var service = new CategoryService(new UnitOfWork(context));

            var categoryId = await service.CreateCategoryAsync(
                new CreateCategoryDto
                {
                    Name = "Programming"
                });

            await service.CreateSubCategoryAsync(
                categoryId,
                new CreateSubCategoryDto
                {
                    Name = "CSharp"
                });

            await Assert.ThrowsAsync<InvalidOperationException>(
                () => service.CreateSubCategoryAsync(
                    categoryId,
                    new CreateSubCategoryDto
                    {
                        Name = "csharp"
                    }));
        }

        /// <summary>
        /// Verifies that updating a subcategory modifies its persisted name.
        /// </summary>
        [Fact]
        public async Task UpdateSubCategory_ShouldChangeName()
        {
            await using var context = CreateDbContext();
            var service = new CategoryService(new UnitOfWork(context));

            var categoryId = await service.CreateCategoryAsync(
                new CreateCategoryDto
                {
                    Name = "Programming"
                });

            var subCategoryId = await service.CreateSubCategoryAsync(
                categoryId,
                new CreateSubCategoryDto
                {
                    Name = "CSharp"
                });

            await service.UpdateSubCategoryAsync(
                subCategoryId,
                new UpdateSubCategoryDto
                {
                    Name = "Java"
                });

            var subCategory =
                await context.SubCategories.FindAsync(subCategoryId);

            Assert.NotNull(subCategory);
            Assert.Equal("Java", subCategory.Name);
        }

        /// <summary>
        /// Verifies that deleting a subcategory removes it from persistence.
        /// </summary>
        [Fact]
        public async Task DeleteSubCategory_ShouldRemoveSubCategory()
        {
            await using var context = CreateDbContext();
            var service = new CategoryService(new UnitOfWork(context));

            var categoryId = await service.CreateCategoryAsync(
                new CreateCategoryDto
                {
                    Name = "Programming"
                });

            var subCategoryId = await service.CreateSubCategoryAsync(
                categoryId,
                new CreateSubCategoryDto
                {
                    Name = "CSharp"
                });

            await service.DeleteSubCategoryAsync(subCategoryId);

            var subCategory =
                await context.SubCategories.FindAsync(subCategoryId);

            Assert.Null(subCategory);
        }
    }
}
