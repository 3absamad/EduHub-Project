using EduHub.Domain.Entities.Assessments;
using EduHub.Domain.Entities.Transactions;
using EduHub.Domain.Entities.CourseManagment;
using System;
using System.Collections.Generic;
using System.Text;

namespace EduHub.Domain.Entities.UserManagment
{
    /// <summary>Represents a student profile.</summary>
    public class Student
    {
        /// <summary>Gets or sets the student identifier.</summary>
        public int StudentId { get; set; }
        /// <summary>Gets or sets the student's education level.</summary>
        public string EducationLevel { get; set; } = string.Empty;
        /// <summary>Gets or sets the student's date of birth.</summary>
        public DateOnly DateOfBirth { get; set; }

        /// <summary>Gets or sets the associated user account.</summary>
        public User User { get; set; } = null!;
        /// <summary>Gets the student's enrollments.</summary>
        public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
        /// <summary>Gets the student's quiz attempts.</summary>
        public ICollection<QuizAttempt> QuizAttempts { get; set; } = new List<QuizAttempt>();
        /// <summary>Gets the student's course reviews.</summary>
        public ICollection<Review> Reviews { get; set; } = new List<Review>();
        /// <summary>Gets the student's lesson progress records.</summary>
        public ICollection<LessonProgress> LessonProgresses { get; set; } = new List<LessonProgress>();
        /// <summary>Gets the student's lesson bookmarks.</summary>
        public ICollection<Bookmark> Bookmarks { get; set; } = new List<Bookmark>();
        /// <summary>Gets the student's lesson notes.</summary>
        public ICollection<Note> Notes { get; set; } = new List<Note>();

    }
}
