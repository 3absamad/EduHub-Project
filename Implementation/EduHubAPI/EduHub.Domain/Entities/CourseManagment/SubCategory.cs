using System;
using System.Collections.Generic;
using System.Text;

namespace EduHub.Domain.Entities.CourseManagment
{
    /// <summary>Represents a subcategory within a course category.</summary>
    public class SubCategory
    {
        /// <summary>Gets or sets the subcategory identifier.</summary>
        public int Id { get; set; }
        /// <summary>Gets or sets the subcategory name.</summary>
        public string Name { get; set; } = string.Empty;
        /// <summary>Gets or sets the parent category identifier.</summary>
        public int CategoryId { get; set; }

        /// <summary>Gets or sets the parent category.</summary>
        public Category Category { get; set; } = null!;
        /// <summary>Gets the courses in this subcategory.</summary>
        public ICollection<Course> Courses { get; set; } = new List<Course>();
    }
}
