namespace EduHub.Application.Common.DTOs.CategoryDtos
{
    /// <summary>
    /// Data required to update an existing category.
    /// </summary>
    public class UpdateCategoryDto
    {
        /// <summary>Gets or sets the updated category name.</summary>
        public string Name { get; set; } = string.Empty;
        /// <summary>Gets or sets the updated optional category description.</summary>
        public string? Description { get; set; }
    }
}
