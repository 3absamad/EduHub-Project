namespace EduHub.Application.Dtos.QuizDtos;

/// <summary>Contains a quiz answer option for create or update operations.</summary>
/// <param name="OptionText">The option text.</param><param name="IsCorrect">Whether the option is correct.</param>
public record QuestionOptionRequest(string OptionText, bool IsCorrect);
/// <summary>Contains a quiz question for create or update operations.</summary>
/// <param name="QuestionText">The question text.</param><param name="QuestionType">The question type.</param><param name="Points">The question score value.</param><param name="Options">The answer options.</param>
public record QuestionRequest(string QuestionText, string QuestionType, int Points, List<QuestionOptionRequest> Options);
/// <summary>Contains data for creating a quiz.</summary>
/// <param name="LessonId">The lesson identifier.</param><param name="Title">The quiz title.</param><param name="PassingScore">The passing score.</param><param name="TimeLimitMinutes">The time limit in minutes.</param><param name="Questions">The quiz questions.</param>
public record CreateQuizRequest(int LessonId, string Title, int PassingScore, int TimeLimitMinutes, List<QuestionRequest> Questions);
/// <summary>Contains data for updating a quiz.</summary>
/// <param name="Title">The quiz title.</param><param name="PassingScore">The passing score.</param><param name="TimeLimitMinutes">The time limit in minutes.</param><param name="Questions">The quiz questions.</param>
public record UpdateQuizRequest(string Title, int PassingScore, int TimeLimitMinutes, List<QuestionRequest> Questions);
/// <summary>Represents an answer option returned to a client.</summary>
/// <param name="OptionId">The option identifier.</param><param name="OptionText">The option text.</param><param name="IsCorrect">Whether the option is correct (only populated for instructors/admins).</param>
public record QuizOptionResponse(int OptionId, string OptionText, bool? IsCorrect = null);
/// <summary>Represents a quiz question returned to a client.</summary>
/// <param name="Id">The question identifier.</param><param name="QuestionText">The question text.</param><param name="QuestionType">The question type.</param><param name="Points">The question score value.</param><param name="Options">The answer options.</param>
public record QuizQuestionResponse(int Id, string QuestionText, string QuestionType, int Points, IReadOnlyList<QuizOptionResponse> Options);
/// <summary>Represents a quiz returned to a client.</summary>
/// <param name="Id">The quiz identifier.</param><param name="LessonId">The lesson identifier.</param><param name="Title">The quiz title.</param><param name="PassingScore">The passing score.</param><param name="TimeLimitMinutes">The time limit in minutes.</param><param name="IsPublished">Whether the quiz is published.</param><param name="Questions">The quiz questions.</param>
public record QuizResponse(int Id, int LessonId, string Title, int PassingScore, int TimeLimitMinutes, bool IsPublished, IReadOnlyList<QuizQuestionResponse> Questions);
/// <summary>Contains answers submitted for a quiz.</summary>
/// <param name="Answers">The submitted answers.</param>
public record SubmitQuizRequest(List<StudentAnswerRequest> Answers);
/// <summary>Contains one selected answer submitted by a student.</summary>
/// <param name="QuestionId">The question identifier.</param><param name="SelectedOptionId">The selected option identifier.</param>
public record StudentAnswerRequest(int QuestionId, int SelectedOptionId);
/// <summary>Represents the result of a quiz attempt.</summary>
/// <param name="AttemptId">The attempt identifier.</param><param name="QuizId">The quiz identifier.</param><param name="Score">The achieved score.</param><param name="TotalPoints">The total possible points.</param><param name="IsPassed">Whether the attempt passed.</param><param name="AttemptDate">When the attempt occurred.</param>
public record QuizResultResponse(int AttemptId, int QuizId, int Score, int TotalPoints, bool IsPassed, DateTime AttemptDate);
