using EduHub.Domain.Entities.CourseManagment;
using System;
using System.Collections.Generic;
using System.Text;

namespace EduHub.Domain.Entities.Assessments
{
    /// <summary>Represents a quiz associated with a lesson.</summary>
    public class Quiz
    {
        /// <summary>Gets or sets the quiz identifier.</summary>
        public int Id { get; set; }
        /// <summary>Gets or sets the related lesson identifier.</summary>
        public int LessonId { get; set; }
        /// <summary>Gets or sets the quiz title.</summary>
        public string Title { get; set; } = string.Empty;
        /// <summary>Gets or sets the score required to pass.</summary>
        public int PassingScore { get; set; }
        /// <summary>Gets or sets the time limit in minutes.</summary>
        public int TimeLimitMinutes { get; set; }
        /// <summary>Gets or sets whether the quiz is published.</summary>
        public bool IsPublished { get; set; }

        /// <summary>Gets or sets the related lesson.</summary>
        public Lesson Lesson { get; set; } = null!;
        /// <summary>Gets the quiz questions.</summary>
        public ICollection<Question> Questions { get; set; } = new List<Question>();    
        /// <summary>Gets attempts submitted for the quiz.</summary>
        public ICollection<QuizAttempt> Attempts { get; set; }  = new List<QuizAttempt>();
    }

}
