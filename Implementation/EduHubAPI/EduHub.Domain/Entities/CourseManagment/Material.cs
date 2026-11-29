using System;
using System.Collections.Generic;
using System.Text;

namespace EduHub.Domain.Entities.CourseManagment
{
    public class Material
    {
        public int Id { get; set; }
        public int LessonId { get; set; }
        public string FileUrl { get; set; } = string.Empty;
        public string MaterialType { get; set; } = string.Empty;
        public int FileSizeMB { get; set; }

        public Lesson Lesson { get; set; } = null!;

    }
}
