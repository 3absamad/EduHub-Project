namespace EduHub.Application.Common.DTOs.CategoryDtos
{
    /// <summary>
    /// Data required to create a new category.
    /// </summary>
    public class CreateCategoryDto
    {
        /// <summary>Gets or sets the category name.</summary>
        public string Name { get; set; } = string.Empty;
        /// <summary>Gets or sets the optional category description.</summary>
        public string? Description { get; set; }
    }
}
