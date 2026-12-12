using System;
using System.Collections.Generic;
using System.Text;

namespace EduHub.Domain.Entities.Assessments
{
    /// <summary>Represents a student's selected answer during a quiz attempt.</summary>
    public class StudentAnswer
    {
        /// <summary>Gets or sets the answer identifier.</summary>
        public int AnswerId { get; set; }
        /// <summary>Gets or sets the quiz attempt identifier.</summary>
        public int AttemptId { get; set; }
        /// <summary>Gets or sets the question identifier.</summary>
        public int QuestionId { get; set; }
        /// <summary>Gets or sets the selected option identifier.</summary>
        public int SelectedOptionId { get; set; }

        /// <summary>Gets or sets the related quiz attempt.</summary>
        public QuizAttempt QuizAttempt { get; set; } = null!;
        /// <summary>Gets or sets the answered question.</summary>
        public Question Question { get; set; } = null!;
        /// <summary>Gets or sets the selected option.</summary>
        public QuestionOption SelectedOption { get; set; } = null!;
    }
}
