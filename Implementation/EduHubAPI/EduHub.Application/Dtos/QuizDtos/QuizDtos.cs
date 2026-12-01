namespace EduHub.Application.Dtos.QuizDtos;

public record QuestionOptionRequest(string OptionText, bool IsCorrect);
public record QuestionRequest(string QuestionText, string QuestionType, int Points, List<QuestionOptionRequest> Options);
public record CreateQuizRequest(int LessonId, string Title, int PassingScore, int TimeLimitMinutes, List<QuestionRequest> Questions);
public record UpdateQuizRequest(string Title, int PassingScore, int TimeLimitMinutes, List<QuestionRequest> Questions);
public record QuizOptionResponse(int OptionId, string OptionText);
public record QuizQuestionResponse(int Id, string QuestionText, string QuestionType, int Points, IReadOnlyList<QuizOptionResponse> Options);
public record QuizResponse(int Id, int LessonId, string Title, int PassingScore, int TimeLimitMinutes, bool IsPublished, IReadOnlyList<QuizQuestionResponse> Questions);
public record SubmitQuizRequest(List<StudentAnswerRequest> Answers);
public record StudentAnswerRequest(int QuestionId, int SelectedOptionId);
public record QuizResultResponse(int AttemptId, int QuizId, int Score, int TotalPoints, bool IsPassed, DateTime AttemptDate);
