using EduHub.Domain.Entities.UserManagment;
using System;
using System.Collections.Generic;
using System.Text;

namespace EduHub.Domain.Entities.CourseManagment
{
    public class LessonProgress
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public int LessonId { get; set; }
        public DateTime CompletedAt { get; set; } = DateTime.UtcNow;

        public Student Student { get; set; } = null!;
        public Lesson Lesson { get; set; } = null!;
    }
}
