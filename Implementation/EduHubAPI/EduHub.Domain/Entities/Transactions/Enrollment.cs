using EduHub.Domain.Entities.CourseManagment;
using EduHub.Domain.Entities.UserManagment;
using System;
using System.Collections.Generic;
using System.Text;

namespace EduHub.Domain.Entities.Transactions
{
    /// <summary>Represents a student's enrollment in a course.</summary>
    public class Enrollment
    {
        /// <summary>Gets or sets the enrollment identifier.</summary>
        public int EnrollmentId { get; set; }
        /// <summary>Gets or sets the student identifier.</summary>
        public int StudentId { get; set; }
        /// <summary>Gets or sets the course identifier.</summary>
        public int CourseId { get; set; }
        /// <summary>Gets or sets when the enrollment was created.</summary>
        public DateTime EnrollmentDate { get; set; }
        /// <summary>Gets or sets the student's course progress percentage.</summary>
        public decimal ProgressPercentage { get; set; }
        /// <summary>Gets or sets the enrollment status.</summary>
        public string Status { get; set; } = string.Empty;

        /// <summary>Gets or sets the enrolled student.</summary>
        public Student Student { get; set; } = null!;
        /// <summary>Gets or sets the enrolled course.</summary>
        public Course Course { get; set; } = null!;
        /// <summary>Gets or sets the associated payment.</summary>
        public Payment? Payment { get; set; }
        /// <summary>Gets or sets the awarded certificate.</summary>
        public Certificate? Certificate { get; set; }
    }
}
