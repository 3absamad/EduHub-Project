using EduHub.Domain.Entities.Assessments;
using EduHub.Domain.Entities.Transactions;
using EduHub.Domain.Entities.CourseManagment;
using System;
using System.Collections.Generic;
using System.Text;

namespace EduHub.Domain.Entities.UserManagment
{
    public class Student : User
    {
        public int StudentId { get; set; }
        public string EducationLevel { get; set; } = string.Empty;
        public DateOnly DateOfBirth { get; set; }

        public User User { get; set; } = null!;
        public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
        public ICollection<QuizAttempt> QuizAttempts { get; set; } = new List<QuizAttempt>();
        public ICollection<Review> Reviews { get; set; }= new List<Review>();
        public ICollection<LessonProgress> LessonProgresses { get; set; } = new List<LessonProgress>();
        public ICollection<Bookmark> Bookmarks { get; set; } = new List<Bookmark>();
        public ICollection<Note> Notes { get; set; } = new List<Note>();

    }
}
