using System;
using System.Collections.Generic;
using System.Text;

namespace EduHub.Domain.Entities.Assessments
{
    /// <summary>Represents a question belonging to a quiz.</summary>
    public class Question
    {
        /// <summary>Gets or sets the question identifier.</summary>
        public int Id { get; set; }
        /// <summary>Gets or sets the owning quiz identifier.</summary>
        public int QuizId { get; set; }
        /// <summary>Gets or sets the question text.</summary>
        public string QuestionText { get; set; } = string.Empty;
        /// <summary>Gets or sets the question type.</summary>
        public string QuestionType { get; set; } = string.Empty;
        /// <summary>Gets or sets the number of points awarded for the question.</summary>
        public int Points { get; set; }

        /// <summary>Gets or sets the owning quiz.</summary>
        public Quiz Quiz { get; set; } = null!;
        /// <summary>Gets the answer options for the question.</summary>
        public ICollection<QuestionOption> Options { get; set; } = new List<QuestionOption>();
        /// <summary>Gets the student answers submitted for the question.</summary>
        public ICollection<StudentAnswer> StudentAnswers { get; set; }  = new List<StudentAnswer>();
    }
}
