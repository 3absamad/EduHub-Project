using System;
using System.Collections.Generic;
using System.Text;

namespace EduHub.Domain.Entities.CourseManagment
{
    /// <summary>Represents a top-level course category.</summary>
    public class Category
    {
        /// <summary>Gets or sets the category identifier.</summary>
        public int Id { get; set; }
        /// <summary>Gets or sets the category name.</summary>
        public string Name { get; set; } = string.Empty;
        /// <summary>Gets or sets the optional category description.</summary>
        public string? Description { get; set; }

        /// <summary>Gets the subcategories belonging to the category.</summary>
        public ICollection<SubCategory> SubCategories { get; set; } = new List<SubCategory>();
    }
}
