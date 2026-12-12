using System;
using System.Collections.Generic;
using System.Text;

namespace EduHub.Domain.Entities.Assessments
{
    /// <summary>Represents an answer option for a quiz question.</summary>
    public class QuestionOption
    {
        /// <summary>Gets or sets the option identifier.</summary>
        public int OptionId { get; set; }
        /// <summary>Gets or sets the related question identifier.</summary>
        public int QuestionId { get; set; }
        /// <summary>Gets or sets the option text.</summary>
        public string OptionText { get; set; } = string.Empty;
        /// <summary>Gets or sets whether the option is correct.</summary>
        public bool IsCorrect { get; set; }

        /// <summary>Gets or sets the related question.</summary>
        public Question Question { get; set; } = null!;
        /// <summary>Gets the student answers that selected this option.</summary>
        public ICollection<StudentAnswer> StudentAnswers { get; set; }= new List<StudentAnswer>();
    }
}
