
namespace EduHub.Application.Common.DTOs
{
    /// <summary>Legacy DTO for creating a quiz.</summary>
    public class CreateQuizDto
    {
        /// <summary>Gets or sets the quiz title.</summary>
        public string Title { get; set; } = string.Empty;

        /// <summary>Gets or sets the minimum percentage required to pass.</summary>
        public int PassingScore { get; set; }

        /// <summary>Gets or sets the quiz questions.</summary>
        public List<CreateQuestionDto> Questions { get; set; } = new();
    }

    /// <summary>Represents a question within <see cref="CreateQuizDto"/>.</summary>
    public class CreateQuestionDto
    {
        /// <summary>Gets or sets the question text.</summary>
        public string QuestionText { get; set; } = string.Empty;

        /// <summary>Gets or sets the question type.</summary>
        public string QuestionType { get; set; } = string.Empty;

        /// <summary>Gets or sets the point value of the question.</summary>
        public int Points { get; set; }

        /// <summary>Gets or sets the answer options for the question.</summary>
        public List<CreateQuestionOptionDto> Options { get; set; } = new();
    }

    /// <summary>Represents an answer option within <see cref="CreateQuestionDto"/>.</summary>
    public class CreateQuestionOptionDto
    {
        /// <summary>Gets or sets the option text.</summary>
        public string OptionText { get; set; } = string.Empty;

        /// <summary>Gets or sets a value indicating whether this option is correct.</summary>
        public bool IsCorrect { get; set; }
    }
}
