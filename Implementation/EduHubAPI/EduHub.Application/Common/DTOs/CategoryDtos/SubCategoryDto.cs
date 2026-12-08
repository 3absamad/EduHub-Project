namespace EduHub.Application.Common.DTOs.CategoryDtos
{
    /// <summary>
    /// Represents a subcategory.
    /// </summary>
    public class SubCategoryDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int CategoryId { get; set; }
    }
}
