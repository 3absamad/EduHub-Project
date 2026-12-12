
namespace EduHub.Application.Common.DTOs.CategoryDtos
{
    /// <summary>
    /// Data required to update an existing subcategory.
    /// </summary>
    public class UpdateSubCategoryDto
    {
        /// <summary>Gets or sets the updated subcategory name.</summary>
        public string Name { get; set; } = string.Empty;
    }
}
