using EduHub.Domain.Entities.Assessments;
using System;
using System.Collections.Generic;
using System.Text;

namespace EduHub.Domain.Entities.CourseManagment
{
    /// <summary>Represents a lesson within a course module.</summary>
    public class Lesson
    {
        /// <summary>Gets or sets the lesson identifier.</summary>
        public int Id { get; set; }
        /// <summary>Gets or sets the module identifier.</summary>
        public int ModuleId { get; set; }
        /// <summary>Gets or sets the lesson title.</summary>
        public string Title { get; set; } = string.Empty;
        /// <summary>Gets or sets the lesson content type.</summary>
        public string ContentType { get; set; } = string.Empty;
        /// <summary>Gets or sets the lesson duration in minutes.</summary>
        public int DurationInMinutes { get; set; }
        /// <summary>Gets or sets the lesson display order.</summary>
        public int OrderIndex { get; set; }
        /// <summary>Gets or sets the associated video blob name.</summary>
        public string? VideoBlobName { get; set; }     
        /// <summary>Gets or sets the lesson transcript.</summary>
        public string? TranscriptText { get; set; }    
        /// <summary>Gets or sets the lesson text content.</summary>
        public string? ContentText { get; set; }      
        /// <summary>Gets or sets whether the lesson is available as a preview.</summary>
        public bool IsPreview { get; set; } 

        /// <summary>Gets or sets the containing module.</summary>
        public Module Module { get; set; } = null!;
        /// <summary>Gets or sets the generated lesson summary.</summary>
        public LessonSummary? Summary { get; set; }
        /// <summary>Gets the lesson materials.</summary>
        public ICollection<Material> Materials { get; set; } = new List<Material>();
        /// <summary>Gets the quizzes associated with the lesson.</summary>
        public ICollection<Quiz> Quizzes { get; set; } = new List<Quiz>();
    }
}
