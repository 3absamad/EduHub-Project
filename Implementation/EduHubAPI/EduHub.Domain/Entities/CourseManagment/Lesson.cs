using EduHub.Domain.Entities.Assessments;
using System;
using System.Collections.Generic;
using System.Text;

namespace EduHub.Domain.Entities.CourseManagment
{
    public class Lesson
    {
        public int Id { get; set; }
        public int ModuleId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string ContentType { get; set; } = string.Empty;
        public int DurationInMinutes { get; set; }
        public int OrderIndex { get; set; }
        public string? VideoBlobName { get; set; }     
        public string? TranscriptText { get; set; }    
        public string? ContentText { get; set; }      
        public bool IsPreview { get; set; } 


        public Module Module { get; set; } = null!;
        public LessonSummary? Summary { get; set; }
        public ICollection<Material> Materials { get; set; } = new List<Material>();
        public ICollection<Quiz> Quizzes { get; set; } = new List<Quiz>();
    }
}
