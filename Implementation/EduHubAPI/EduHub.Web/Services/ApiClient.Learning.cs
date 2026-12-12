using System.Net.Http.Headers;
using EduHub.Application.Dtos.CertificateDtos;
using EduHub.Application.Dtos.LearningDtos;
using EduHub.Application.Dtos.QuizDtos;
using Microsoft.AspNetCore.Authentication;

namespace EduHub.Web.Services;

public sealed partial class ApiClient
{
    // ── Learning (Progress, Notes, Bookmarks) ─────────────────────────────────
    /// <summary>Gets the current student's progress for a course.</summary>
    public Task<ApiResult<CourseProgressResponse>> GetCourseProgressAsync(int courseId) =>
        Send<CourseProgressResponse>(HttpMethod.Get, $"api/progress/courses/{courseId}", withToken: true);

    /// <summary>Marks a lesson as completed for the current student.</summary>
    public Task<ApiResult<object>> MarkLessonCompleteAsync(int lessonId) =>
        Send<object>(HttpMethod.Post, $"api/progress/lessons/{lessonId}/complete", withToken: true);

    /// <summary>Gets all personal notes created by the current student for a lesson.</summary>
    public Task<ApiResult<List<NoteResponse>>> GetLessonNotesAsync(int lessonId) =>
        Send<List<NoteResponse>>(HttpMethod.Get, $"api/notes/lessons/{lessonId}", withToken: true);

    /// <summary>Creates a new personal note on a lesson.</summary>
    public Task<ApiResult<NoteResponse>> AddNoteAsync(int lessonId, string content) =>
        Send<NoteResponse>(HttpMethod.Post, "api/notes", new NoteRequest(lessonId, content), withToken: true);

    /// <summary>Updates an existing personal note.</summary>
    public Task<ApiResult<NoteResponse>> UpdateNoteAsync(int noteId, int lessonId, string content) =>
        Send<NoteResponse>(HttpMethod.Put, $"api/notes/{noteId}", new NoteRequest(lessonId, content), withToken: true);

    /// <summary>Deletes a personal note.</summary>
    public Task<ApiResult<object>> DeleteNoteAsync(int noteId) =>
        Send<object>(HttpMethod.Delete, $"api/notes/{noteId}", withToken: true);

    /// <summary>Gets all lesson bookmarks for the current student.</summary>
    public Task<ApiResult<List<BookmarkResponse>>> GetBookmarksAsync() =>
        Send<List<BookmarkResponse>>(HttpMethod.Get, "api/bookmarks", withToken: true);

    /// <summary>Bookmarks a lesson for the current student.</summary>
    public Task<ApiResult<BookmarkResponse>> AddBookmarkAsync(int lessonId) =>
        Send<BookmarkResponse>(HttpMethod.Post, $"api/bookmarks/lessons/{lessonId}", withToken: true);

    /// <summary>Deletes a bookmark by identifier.</summary>
    public Task<ApiResult<object>> DeleteBookmarkAsync(int bookmarkId) =>
        Send<object>(HttpMethod.Delete, $"api/bookmarks/{bookmarkId}", withToken: true);

    // ── Quizzes ───────────────────────────────────────────────────────────────
    /// <summary>Gets a published quiz for a student.</summary>
    public Task<ApiResult<QuizResponse>> GetQuizForStudentAsync(int quizId) =>
        Send<QuizResponse>(HttpMethod.Get, $"api/quizzes/{quizId}", withToken: true);

    /// <summary>Submits a student's quiz answers for grading.</summary>
    public Task<ApiResult<QuizResultResponse>> SubmitQuizAsync(int quizId, SubmitQuizRequest request) =>
        Send<QuizResultResponse>(HttpMethod.Post, $"api/quizzes/{quizId}/submit", request, withToken: true);

    /// <summary>Gets the quiz for a lesson for an instructor or administrator.</summary>
    public Task<ApiResult<QuizResponse>> GetQuizByLessonAsync(int lessonId) =>
        Send<QuizResponse>(HttpMethod.Get, $"api/quizzes/lessons/{lessonId}", withToken: true);

    /// <summary>Creates a quiz for a lesson.</summary>
    public Task<ApiResult<QuizResponse>> CreateQuizAsync(CreateQuizRequest request) =>
        Send<QuizResponse>(HttpMethod.Post, "api/quizzes", request, withToken: true);

    /// <summary>Updates an existing quiz.</summary>
    public Task<ApiResult<QuizResponse>> UpdateQuizAsync(int quizId, UpdateQuizRequest request) =>
        Send<QuizResponse>(HttpMethod.Put, $"api/quizzes/{quizId}", request, withToken: true);

    /// <summary>Deletes a quiz.</summary>
    public Task<ApiResult<object>> DeleteQuizAsync(int quizId) =>
        Send<object>(HttpMethod.Delete, $"api/quizzes/{quizId}", withToken: true);

    // ── Certificates ──────────────────────────────────────────────────────────
    /// <summary>Gets all certificates earned by the current student.</summary>
    public Task<ApiResult<List<CertificateResponse>>> MyCertificatesAsync() =>
        Send<List<CertificateResponse>>(HttpMethod.Get, "api/certificates/mine", withToken: true);

    /// <summary>Evaluates course completion and issues or retrieves a certificate.</summary>
    public Task<ApiResult<CertificateResponse>> EvaluateCertificateAsync(int courseId) =>
        Send<CertificateResponse>(HttpMethod.Post, $"api/certificates/courses/{courseId}/evaluate", withToken: true);

    /// <summary>Gets a certificate by identifier.</summary>
    public Task<ApiResult<CertificateResponse>> GetCertificateAsync(int id) =>
        Send<CertificateResponse>(HttpMethod.Get, $"api/certificates/{id}", withToken: true);

    /// <summary>Verifies a certificate publicly by its verification code.</summary>
    public Task<ApiResult<CertificateVerificationResponse>> VerifyCertificateAsync(string code) =>
        Send<CertificateVerificationResponse>(HttpMethod.Get, $"api/certificates/verify/{Uri.EscapeDataString(code.Trim())}");

    /// <summary>Downloads the PDF bytes of a certificate belonging to the current student.</summary>
    public async Task<(bool Ok, byte[]? Bytes, string FileName, string? Error)> DownloadCertificatePdfAsync(int id)
    {
        var req = new HttpRequestMessage(HttpMethod.Get, $"api/certificates/{id}/download");
        if (await accessor.HttpContext!.GetTokenAsync("access_token") is { } token)
            req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

        try
        {
            using var res = await http.SendAsync(req);
            if (!res.IsSuccessStatusCode)
                return (false, null, "certificate.pdf", await ErrorAsync(res));

            var bytes = await res.Content.ReadAsByteArrayAsync();
            var fileName = res.Content.Headers.ContentDisposition?.FileNameStar
                ?? res.Content.Headers.ContentDisposition?.FileName?.Trim('"')
                ?? $"certificate-{id}.pdf";
            return (true, bytes, fileName, null);
        }
        catch (HttpRequestException)
        {
            return (false, null, "certificate.pdf", "The server could not be reached. Please try again in a moment.");
        }
    }
}
