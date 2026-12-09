
namespace EduHub.Application.Common.DTOs.CategoryDtos
{
    /// <summary>
    /// Represents a category and its subcategories.
    /// </summary>
    public class CategoryDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public List<SubCategoryDto> SubCategories { get; set; } = new();
    }
}
