namespace EduHub.Application.Common.DTOs.CategoryDtos
{
    /// <summary>
    /// Data required to create a new subcategory.
    /// </summary>
    public class CreateSubCategoryDto
    {
        /// <summary>Gets or sets the subcategory name.</summary>
        public string Name { get; set; } = string.Empty;
    }
}
