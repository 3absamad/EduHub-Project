
namespace EduHub.Application.Common.DTOs.CategoryDtos
{
    /// <summary>
    /// Represents a category and its subcategories.
    /// </summary>
    public class CategoryDto
    {
        /// <summary>Gets or sets the category identifier.</summary>
        public int Id { get; set; }
        /// <summary>Gets or sets the category name.</summary>
        public string Name { get; set; } = string.Empty;
        /// <summary>Gets or sets the optional category description.</summary>
        public string? Description { get; set; }
        /// <summary>Gets or sets the subcategories belonging to this category.</summary>
        public List<SubCategoryDto> SubCategories { get; set; } = new();
    }
}
