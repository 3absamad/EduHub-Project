
namespace EduHub.Application.Common.DTOs
{
    /// <summary>Represents the result of a submitted quiz attempt.</summary>
    public class QuizResultDto
    {
        /// <summary>Gets or sets the quiz-attempt identifier.</summary>
        public int QuizAttemptId { get; set; }

        /// <summary>Gets or sets the achieved score.</summary>
        public int Score { get; set; }

        /// <summary>Gets or sets whether the attempt passed.</summary>
        public bool IsPassed { get; set; }
    }
}
