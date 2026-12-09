
namespace EduHub.Application.Common.DTOs
{
    /// <summary>Contains answers submitted for a quiz.</summary>
    public class SubmitQuizDto
    {
        /// <summary>Gets the submitted answers.</summary>
        public List<SubmitAnswerDto> Answers { get; set; } = new();
    }

    /// <summary>Contains a student's selected answer for one question.</summary>
    public class SubmitAnswerDto
    {
        /// <summary>Gets or sets the question identifier.</summary>
        public int QuestionId { get; set; }

        /// <summary>Gets or sets the selected option identifier.</summary>
        public int SelectedOptionId { get; set; }
    }
}
