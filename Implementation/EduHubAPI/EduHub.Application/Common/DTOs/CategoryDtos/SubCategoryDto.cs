namespace EduHub.Application.Common.DTOs.CategoryDtos
{
    /// <summary>
    /// Represents a subcategory.
    /// </summary>
    public class SubCategoryDto
    {
        /// <summary>Gets or sets the subcategory identifier.</summary>
        public int Id { get; set; }
        /// <summary>Gets or sets the subcategory name.</summary>
        public string Name { get; set; } = string.Empty;
        /// <summary>Gets or sets the parent category identifier.</summary>
        public int CategoryId { get; set; }
    }
}
