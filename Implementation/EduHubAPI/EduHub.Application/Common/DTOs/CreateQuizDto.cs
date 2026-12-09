
namespace EduHub.Application.Common.DTOs
{
    public class CreateQuizDto
    {
        public string Title { get; set; } = string.Empty;

        public int PassingScore { get; set; }

        public List<CreateQuestionDto> Questions { get; set; } = new();
    }

    public class CreateQuestionDto
    {
        public string QuestionText { get; set; } = string.Empty;

        public string QuestionType { get; set; } = string.Empty;

        public int Points { get; set; }

        public List<CreateQuestionOptionDto> Options { get; set; } = new();
    }

    public class CreateQuestionOptionDto
    {
        public string OptionText { get; set; } = string.Empty;

        public bool IsCorrect { get; set; }
    }
}
