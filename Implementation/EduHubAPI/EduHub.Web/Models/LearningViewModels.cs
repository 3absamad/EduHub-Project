using EduHub.Application.Dtos.CertificateDtos;
using EduHub.Application.Dtos.LearningDtos;
using EduHub.Application.Dtos.QuizDtos;
using EduHub.Web.Services;

namespace EduHub.Web.Models;

/// <summary>View model for the student course learning and lesson player page.</summary>
public sealed class LearningCourseViewModel
{
    /// <summary>Gets or sets the course details.</summary>
    public CourseDetailsItem? Course { get; set; }
    /// <summary>Gets or sets the student's progress in the course.</summary>
    public CourseProgressResponse? Progress { get; set; }
    /// <summary>Gets or sets an optional error message when the course or progress cannot be loaded.</summary>
    public string? Error { get; set; }
    /// <summary>Gets or sets the currently selected lesson.</summary>
    public LessonItem? CurrentLesson { get; set; }
    /// <summary>Gets or sets the playback URL for the current lesson video, if available.</summary>
    public string? VideoUrl { get; set; }
    /// <summary>Gets or sets an error message if the lesson video stream could not be retrieved.</summary>
    public string? VideoError { get; set; }
    /// <summary>Gets or sets the student's notes for the current lesson.</summary>
    public List<NoteResponse> Notes { get; set; } = [];
    /// <summary>Gets or sets the bookmark record for the current lesson, if bookmarked.</summary>
    public BookmarkResponse? CurrentBookmark { get; set; }
    /// <summary>Gets or sets the set of completed lesson identifiers in the course.</summary>
    public HashSet<int> CompletedLessonIds { get; set; } = [];
    /// <summary>Gets or sets the set of bookmarked lesson identifiers for the student.</summary>
    public HashSet<int> BookmarkedLessonIds { get; set; } = [];
}

/// <summary>Display item representing a student's bookmarked lesson.</summary>
/// <param name="BookmarkId">The bookmark identifier.</param>
/// <param name="LessonId">The bookmarked lesson identifier.</param>
/// <param name="LessonTitle">The lesson title.</param>
/// <param name="CourseId">The parent course identifier, if resolved.</param>
/// <param name="CourseTitle">The parent course title, if resolved.</param>
/// <param name="CreatedAt">When the bookmark was created.</param>
public sealed record BookmarkListItemView(
    int BookmarkId,
    int LessonId,
    string LessonTitle,
    int? CourseId,
    string? CourseTitle,
    DateTime CreatedAt);

/// <summary>View model for the student's bookmarks page.</summary>
public sealed class BookmarksViewModel
{
    /// <summary>Gets or sets the list of bookmarked lessons.</summary>
    public List<BookmarkListItemView> Items { get; set; } = [];
    /// <summary>Gets or sets an optional error message.</summary>
    public string? Error { get; set; }
}

/// <summary>View model for taking and viewing results of a quiz.</summary>
public sealed class TakeQuizViewModel
{
    /// <summary>Gets or sets the quiz being taken.</summary>
    public QuizResponse? Quiz { get; set; }
    /// <summary>Gets or sets the parent course identifier for navigation.</summary>
    public int? CourseId { get; set; }
    /// <summary>Gets or sets the submission result after completing the quiz.</summary>
    public QuizResultResponse? Result { get; set; }
    /// <summary>Gets or sets an optional error message.</summary>
    public string? Error { get; set; }
}

/// <summary>Editable question entry used in the instructor quiz builder.</summary>
public sealed class ManageQuizQuestionModel
{
    /// <summary>Gets or sets the question text.</summary>
    public string QuestionText { get; set; } = string.Empty;
    /// <summary>Gets or sets the question type.</summary>
    public string QuestionType { get; set; } = "MultipleChoice";
    /// <summary>Gets or sets the question point value.</summary>
    public int Points { get; set; } = 1;
    /// <summary>Gets or sets the answer option texts.</summary>
    public List<string> Options { get; set; } = ["", "", "", ""];
    /// <summary>Gets or sets the 0-based index of the correct option.</summary>
    public int CorrectOptionIndex { get; set; } = 0;
}

/// <summary>View model for creating or editing a lesson quiz as an instructor or admin.</summary>
public sealed class ManageQuizViewModel
{
    /// <summary>Gets or sets the target lesson identifier.</summary>
    public int LessonId { get; set; }
    /// <summary>Gets or sets the parent course identifier.</summary>
    public int CourseId { get; set; }
    /// <summary>Gets or sets the existing quiz identifier when editing.</summary>
    public int? QuizId { get; set; }
    /// <summary>Gets or sets the quiz title.</summary>
    public string Title { get; set; } = string.Empty;
    /// <summary>Gets or sets the passing score percentage.</summary>
    public int PassingScore { get; set; } = 70;
    /// <summary>Gets or sets the quiz time limit in minutes.</summary>
    public int TimeLimitMinutes { get; set; } = 15;
    /// <summary>Gets or sets the list of editable quiz questions.</summary>
    public List<ManageQuizQuestionModel> Questions { get; set; } = [];
    /// <summary>Gets or sets an optional validation or API error message.</summary>
    public string? Error { get; set; }
}

/// <summary>View model for listing the student's earned certificates.</summary>
public sealed class CertificatesIndexViewModel
{
    /// <summary>Gets or sets the student's certificates API result.</summary>
    public ApiResult<List<CertificateResponse>> Certificates { get; set; } = default!;
}

/// <summary>View model for public certificate verification.</summary>
public sealed class CertificateVerifyViewModel
{
    /// <summary>Gets or sets the entered certificate verification code.</summary>
    public string? Code { get; set; }
    /// <summary>Gets or sets the verification API result.</summary>
    public ApiResult<CertificateVerificationResponse>? Result { get; set; }
}
