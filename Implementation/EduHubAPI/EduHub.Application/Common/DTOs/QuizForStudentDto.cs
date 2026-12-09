
namespace EduHub.Application.Common.DTOs
{
    /// <summary>Represents a quiz formatted for student participation.</summary>
    public class QuizForStudentDto
    {
        /// <summary>Gets or sets the quiz identifier.</summary>
        public int Id { get; set; }

        /// <summary>Gets or sets the quiz title.</summary>
        public string Title { get; set; } = string.Empty;

        /// <summary>Gets or sets the passing score.</summary>
        public int PassingScore { get; set; }

        /// <summary>Gets the questions included in the quiz.</summary>
        public List<QuizQuestionForStudentDto> Questions { get; set; } = new();
    }

    /// <summary>Represents a quiz question shown to a student.</summary>
    public class QuizQuestionForStudentDto
    {
        /// <summary>Gets or sets the question identifier.</summary>
        public int Id { get; set; }

        /// <summary>Gets or sets the question text.</summary>
        public string QuestionText { get; set; } = string.Empty;

        /// <summary>Gets or sets the question type.</summary>
        public string QuestionType { get; set; } = string.Empty;

        /// <summary>Gets or sets the question score value.</summary>
        public int Points { get; set; }

        /// <summary>Gets the answer options.</summary>
        public List<QuizOptionForStudentDto> Options { get; set; } = new();
    }

    /// <summary>Represents an answer option shown to a student.</summary>
    public class QuizOptionForStudentDto
    {
        /// <summary>Gets or sets the option identifier.</summary>
        public int OptionId { get; set; }

        /// <summary>Gets or sets the option text.</summary>
        public string OptionText { get; set; } = string.Empty;
    }
}
