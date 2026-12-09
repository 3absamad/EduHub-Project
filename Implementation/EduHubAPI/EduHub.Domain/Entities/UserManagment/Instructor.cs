using System;
using System.Collections.Generic;
using System.Text;
using EduHub.Domain.Entities.CourseManagment;

namespace EduHub.Domain.Entities.UserManagment
{
    /// <summary>Represents an instructor profile.</summary>
    public class Instructor
    {
        /// <summary>Gets or sets the instructor identifier.</summary>
        public int InstructorId { get; set; }
        /// <summary>Gets or sets the instructor qualifications.</summary>
        public string Qualifications { get; set; } = string.Empty;
        /// <summary>Gets or sets the instructor rating.</summary>
        public decimal Rating { get; set; }

        /// <summary>Gets or sets the associated user account.</summary>
        public User User { get; set; } = null!;
        /// <summary>Gets the courses managed by the instructor.</summary>
        public ICollection<Course> Courses { get; set; } = new List<Course>();
    }
}
