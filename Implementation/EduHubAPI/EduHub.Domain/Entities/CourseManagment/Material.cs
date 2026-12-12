using System;
using System.Collections.Generic;
using System.Text;

namespace EduHub.Domain.Entities.CourseManagment
{
    /// <summary>Represents a downloadable or attached lesson material.</summary>
    public class Material
    {
        /// <summary>Gets or sets the material identifier.</summary>
        public int Id { get; set; }
        /// <summary>Gets or sets the lesson identifier.</summary>
        public int LessonId { get; set; }
        /// <summary>Gets or sets the material file URL.</summary>
        public string FileUrl { get; set; } = string.Empty;
        /// <summary>Gets or sets the material type.</summary>
        public string MaterialType { get; set; } = string.Empty;
        /// <summary>Gets or sets the file size in megabytes.</summary>
        public int FileSizeMB { get; set; }

        /// <summary>Gets or sets the lesson containing the material.</summary>
        public Lesson Lesson { get; set; } = null!;

    }
}
