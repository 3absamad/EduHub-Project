using EduHub.Domain.Entities.CourseManagment;
using EduHub.Domain.Entities.UserManagment;
using System;
using System.Collections.Generic;
using System.Text;

namespace EduHub.Domain.Entities.Transactions
{
    /// <summary>Represents a student's review of a course.</summary>
    public class Review
    {
        /// <summary>Gets or sets the review identifier.</summary>
        public int ReviewId { get; set; }
        /// <summary>Gets or sets the course identifier.</summary>
        public int CourseId { get; set; }
        /// <summary>Gets or sets the student identifier.</summary>
        public int StudentId { get; set; }
        /// <summary>Gets or sets the rating value.</summary>
        public int RatingValue { get; set; }
        /// <summary>Gets or sets the review comment.</summary>
        public string Comment { get; set; } = string.Empty;
        /// <summary>Gets or sets when the review was created.</summary>
        public DateTime ReviewDate { get; set; }

        /// <summary>Gets or sets the reviewed course.</summary>
        public Course Course { get; set; } = null!;
        /// <summary>Gets or sets the reviewing student.</summary>
        public Student Student { get; set; } = null!;
    }
}
