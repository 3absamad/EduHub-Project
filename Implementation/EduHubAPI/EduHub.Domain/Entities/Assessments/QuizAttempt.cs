using EduHub.Domain.Entities.UserManagment;
using System;
using System.Collections.Generic;
using System.Text;

namespace EduHub.Domain.Entities.Assessments
{
    /// <summary>Represents one student's attempt at completing a quiz.</summary>
    public class QuizAttempt
    {
        /// <summary>Gets or sets the attempt identifier.</summary>
        public int Id { get; set; }
        /// <summary>Gets or sets the quiz identifier.</summary>
        public int QuizId { get; set; }
        /// <summary>Gets or sets the student identifier.</summary>
        public int StudentId { get; set; }
        /// <summary>Gets or sets when the attempt was submitted.</summary>
        public DateTime AttemptDate { get; set; }
        /// <summary>Gets or sets the achieved score.</summary>
        public int Score { get; set; }
        /// <summary>Gets or sets whether the attempt passed.</summary>
        public bool IsPassed { get; set; }

        /// <summary>Gets or sets the attempted quiz.</summary>
        public Quiz Quiz { get; set; } = null!;
        /// <summary>Gets or sets the student who made the attempt.</summary>
        public Student Student { get; set; } = null!;
        /// <summary>Gets the answers submitted in this attempt.</summary>
        public ICollection<StudentAnswer> StudentAnswers { get; set; } = new List<StudentAnswer>();
    }
}
