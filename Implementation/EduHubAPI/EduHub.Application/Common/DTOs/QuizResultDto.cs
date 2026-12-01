
namespace EduHub.Application.Common.DTOs
{
    public class QuizResultDto
    {
        public int QuizAttemptId { get; set; }

        public int Score { get; set; }

        public bool IsPassed { get; set; }
    }
}
