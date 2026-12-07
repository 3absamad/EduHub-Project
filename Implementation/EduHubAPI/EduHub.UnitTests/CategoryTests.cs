
using EduHub.Application.Common.DTOs.CategoryDtos;
using EduHub.Infrastructure.Persistence;
using EduHub.Infrastructure.Services;
using EduHub.Domain.Entities.CourseManagment;
using Microsoft.EntityFrameworkCore;

namespace EduHub.UnitTests
{
    public class CategoryTests
    {
        private static AppDbContext CreateDbContext()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            return new AppDbContext(options);
        }

        // Test 1: Create category successfully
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

        // Test 2: Prevent duplicate category names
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

        // Test 3: Get all categories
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

        // Test 4: Update category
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

        // Test 5: Delete category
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

        // Test 6: Create subcategory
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

        // Test 7: Prevent duplicate subcategory names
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

        // Test 8: Update subcategory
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

        // Test 9: Delete subcategory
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
