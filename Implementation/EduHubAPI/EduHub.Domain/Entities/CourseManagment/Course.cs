using EduHub.Domain.Entities.Transactions;
using EduHub.Domain.Entities.UserManagment;
using EduHub.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace EduHub.Domain.Entities.CourseManagment
{
    /// <summary>Represents a course published or managed on the platform.</summary>
    public class Course
    {
        /// <summary>Gets or sets the course identifier.</summary>
        public int Id { get; set; }
        /// <summary>Gets or sets the course title.</summary>
        public string Title { get; set; } = string.Empty;
        /// <summary>Gets or sets the course description.</summary>
        public string Description { get; set; } = string.Empty;
        /// <summary>Gets or sets the optional thumbnail URL.</summary>
        public string? ThumbnailUrl { get; set; }
        /// <summary>Gets or sets the course price.</summary>
        public decimal Price { get; set; }
        /// <summary>Gets or sets the course difficulty level.</summary>
        public CourseLevel Level { get; set; }   
        /// <summary>Gets or sets the course publication status.</summary>
        public CourseStatus Status { get; set; } = CourseStatus.Draft;
        /// <summary>Gets or sets the instructor identifier.</summary>
        public int InstructorId { get; set; }
        /// <summary>Gets or sets the subcategory identifier.</summary>
        public int SubCategoryId { get; set; }
        /// <summary>Gets or sets when the course was created.</summary>
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        /// <summary>Gets or sets when the course was published.</summary>
        public DateTime? PublishedAt { get; set; }

        /// <summary>Gets or sets the reviewing administrator identifier.</summary>
        public int? ReviewedByAdminId { get; set; }
        /// <summary>Gets or sets when the course was reviewed.</summary>
        public DateTime? ReviewedAt { get; set; }
        /// <summary>Gets or sets the rejection reason, when applicable.</summary>
        public string? RejectionReason { get; set; }

        /// <summary>Gets or sets the course instructor.</summary>
        public Instructor Instructor { get; set; } = null!;
        /// <summary>Gets or sets the course subcategory.</summary>
        public SubCategory SubCategory { get; set; } = null!;
        /// <summary>Gets or sets the administrator who reviewed the course.</summary>
        public User? ReviewedByAdmin { get; set; } 
        /// <summary>Gets the modules in the course.</summary>
        public ICollection<Module> Modules { get; set; } = new List<Module>();
        /// <summary>Gets the tags assigned to the course.</summary>
        public ICollection<CourseTag> CourseTags { get; set; } = new List<CourseTag>();
        /// <summary>Gets the course enrollments.</summary>
        public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
        /// <summary>Gets the discussion forums for the course.</summary>
        public ICollection<DiscussionForum> DiscussionForums { get; set; } = new List<DiscussionForum>();
        /// <summary>Gets the course reviews.</summary>
        public ICollection<Review> Reviews { get; set; } = new List<Review>();
    }
}
