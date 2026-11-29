using System;
using System.Collections.Generic;
using System.Text;

namespace EduHub.Domain.Entities.CourseManagment
{
    public class Announcement
    {
        public int Id { get; set; }
        public int CourseId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public Course Course { get; set; } = null!;
    }
}
