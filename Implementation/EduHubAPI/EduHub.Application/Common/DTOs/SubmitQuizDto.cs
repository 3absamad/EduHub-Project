
namespace EduHub.Application.Common.DTOs
{
    public class SubmitQuizDto
    {
        public List<SubmitAnswerDto> Answers { get; set; } = new();
    }

    public class SubmitAnswerDto
    {
        public int QuestionId { get; set; }

        public int SelectedOptionId { get; set; }
    }
}
