
namespace EduHub.Application.Common.DTOs
{
    public class QuizForStudentDto
    {
        public int Id { get; set; }

        public string Title { get; set; } = string.Empty;

        public int PassingScore { get; set; }

        public List<QuizQuestionForStudentDto> Questions { get; set; } = new();
    }

    public class QuizQuestionForStudentDto
    {
        public int Id { get; set; }

        public string QuestionText { get; set; } = string.Empty;

        public string QuestionType { get; set; } = string.Empty;

        public int Points { get; set; }

        public List<QuizOptionForStudentDto> Options { get; set; } = new();
    }

    public class QuizOptionForStudentDto
    {
        public int OptionId { get; set; }

        public string OptionText { get; set; } = string.Empty;
    }
}
