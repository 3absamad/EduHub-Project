using System;
using System.Collections.Generic;
using System.Text;
using EduHub.Domain.Entities.CourseManagment;

namespace EduHub.Domain.Entities.UserManagment
{
    public class Instructor : User
    {
        public int InstructorId { get; set; }
        public string Qualifications { get; set; } = string.Empty;
        public decimal Rating { get; set; }

        public User User { get; set; } = null!;
        public ICollection<Course> Courses { get; set; } = new List<Course>();
    }
}
