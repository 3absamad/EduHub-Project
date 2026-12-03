using EduHub.Domain.Entities.Transactions;
using EduHub.Domain.Entities.UserManagment;
using EduHub.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace EduHub.Domain.Entities.CourseManagment
{
    public class Course
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string? ThumbnailUrl { get; set; }
        public decimal Price { get; set; }
        public CourseLevel Level { get; set; }   
        public CourseStatus Status { get; set; } = CourseStatus.Draft;
        public int InstructorId { get; set; }
        public int SubCategoryId { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? PublishedAt { get; set; }

        public int? ReviewedByAdminId { get; set; }
        public DateTime? ReviewedAt { get; set; }
        public string? RejectionReason { get; set; }

        public Instructor Instructor { get; set; } = null!;
        public SubCategory SubCategory { get; set; } = null!;
        public User? ReviewedByAdmin { get; set; } 
        public ICollection<Module> Modules { get; set; } = new List<Module>();
        public ICollection<CourseTag> CourseTags { get; set; } = new List<CourseTag>();
        public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
        public ICollection<DiscussionForum> DiscussionForums { get; set; } = new List<DiscussionForum>();
        public ICollection<Review> Reviews { get; set; } = new List<Review>();
    }
}
