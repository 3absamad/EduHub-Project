using EduHub.Application.Dtos.CertificateDtos;
using EduHub.Application.Dtos.LearningDtos;
using EduHub.Application.Dtos.QuizDtos;
using EduHub.Web.Services;

namespace EduHub.Web.Models;

public sealed class LearningCourseViewModel
{
    public CourseDetailsItem? Course { get; set; }
    public CourseProgressResponse? Progress { get; set; }
    public string? Error { get; set; }
    public LessonItem? CurrentLesson { get; set; }
    public string? VideoUrl { get; set; }
    public string? VideoError { get; set; }
    public List<NoteResponse> Notes { get; set; } = [];
    public BookmarkResponse? CurrentBookmark { get; set; }
    public HashSet<int> CompletedLessonIds { get; set; } = [];
    public HashSet<int> BookmarkedLessonIds { get; set; } = [];
}

public sealed record BookmarkListItemView(
    int BookmarkId,
    int LessonId,
    string LessonTitle,
    int? CourseId,
    string? CourseTitle,
    DateTime CreatedAt);

public sealed class BookmarksViewModel
{
    public List<BookmarkListItemView> Items { get; set; } = [];
    public string? Error { get; set; }
}

public sealed class TakeQuizViewModel
{
    public QuizResponse? Quiz { get; set; }
    public int? CourseId { get; set; }
    public QuizResultResponse? Result { get; set; }
    public string? Error { get; set; }
}

public sealed class ManageQuizQuestionModel
{
    public string QuestionText { get; set; } = string.Empty;
    public string QuestionType { get; set; } = "MultipleChoice";
    public int Points { get; set; } = 1;
    public List<string> Options { get; set; } = ["", "", "", ""];
    public int CorrectOptionIndex { get; set; } = 0;
}

public sealed class ManageQuizViewModel
{
    public int LessonId { get; set; }
    public int CourseId { get; set; }
    public int? QuizId { get; set; }
    public string Title { get; set; } = string.Empty;
    public int PassingScore { get; set; } = 70;
    public int TimeLimitMinutes { get; set; } = 15;
    public List<ManageQuizQuestionModel> Questions { get; set; } = [];
    public string? Error { get; set; }
}

public sealed class CertificatesIndexViewModel
{
    public ApiResult<List<CertificateResponse>> Certificates { get; set; } = default!;
}

public sealed class CertificateVerifyViewModel
{
    public string? Code { get; set; }
    public ApiResult<CertificateVerificationResponse>? Result { get; set; }
}
