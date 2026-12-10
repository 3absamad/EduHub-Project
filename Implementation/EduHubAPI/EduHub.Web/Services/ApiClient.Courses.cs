using System.Text;

namespace EduHub.Web.Services;

public sealed record LessonItem(
    int Id,
    int ModuleId,
    string Title,
    string ContentType,
    int DurationInMinutes,
    int OrderIndex,
    bool IsPreview,
    bool HasVideo,
    string? ContentText,
    string? TranscriptText,
    int? QuizId = null);

public sealed record SectionItem(
    int Id,
    int CourseId,
    string Title,
    int OrderIndex,
    List<LessonItem> Lessons);

public sealed record CourseDetailsItem(
    int Id,
    string Title,
    string Description,
    string? ThumbnailUrl,
    decimal Price,
    int Level,
    int Status,
    int InstructorId,
    string InstructorName,
    int SubCategoryId,
    string SubCategoryName,
    string CategoryName,
    double AverageRating,
    int RatingCount,
    DateTime CreatedAt,
    DateTime? PublishedAt,
    List<SectionItem> Sections,
    string? RejectionReason);

public sealed record SubCategoryItem(int Id, string Name, int CategoryId);

public sealed record CategoryTreeItem(int Id, string Name, string? Description, List<SubCategoryItem> SubCategories);

public sealed partial class ApiClient
{
    public Task<ApiResult<Paged<Course>>> SearchCoursesAsync(
        string? search = null,
        int? categoryId = null,
        int? level = null,
        decimal? minPrice = null,
        decimal? maxPrice = null,
        string? sortBy = null,
        int page = 1,
        int pageSize = 12)
    {
        var qs = new StringBuilder($"api/courses?page={page}&pageSize={pageSize}");
        if (!string.IsNullOrWhiteSpace(search)) qs.Append($"&search={Uri.EscapeDataString(search.Trim())}");
        if (categoryId.HasValue) qs.Append($"&categoryId={categoryId.Value}");
        if (level.HasValue) qs.Append($"&level={level.Value}");
        if (minPrice.HasValue) qs.Append($"&minPrice={minPrice.Value}");
        if (maxPrice.HasValue) qs.Append($"&maxPrice={maxPrice.Value}");
        if (!string.IsNullOrWhiteSpace(sortBy)) qs.Append($"&sortBy={Uri.EscapeDataString(sortBy)}");
        return Send<Paged<Course>>(HttpMethod.Get, qs.ToString());
    }

    public Task<ApiResult<CourseDetailsItem>> CourseDetailsAsync(int id) =>
        Send<CourseDetailsItem>(HttpMethod.Get, $"api/courses/{id}", withToken: true);

    public Task<ApiResult<Course>> CreateCourseAsync(string title, string description, decimal price, int level, int subCategoryId, string? thumbnailUrl) =>
        Send<Course>(HttpMethod.Post, "api/courses", new { title, description, price, level, subCategoryId, thumbnailUrl }, withToken: true);

    public Task<ApiResult<Course>> UpdateCourseAsync(int id, string title, string description, decimal price, int level, int subCategoryId, string? thumbnailUrl) =>
        Send<Course>(HttpMethod.Put, $"api/courses/{id}", new { title, description, price, level, subCategoryId, thumbnailUrl }, withToken: true);

    public Task<ApiResult<Course>> SubmitCourseAsync(int id) =>
        Send<Course>(HttpMethod.Post, $"api/courses/{id}/submit", withToken: true);

    public Task<ApiResult<object>> DeleteCourseAsync(int id) =>
        Send<object>(HttpMethod.Delete, $"api/courses/{id}", withToken: true);

    public Task<ApiResult<List<CategoryTreeItem>>> CategoriesAsync() =>
        Send<List<CategoryTreeItem>>(HttpMethod.Get, "api/categories");

    // ── Sections ──────────────────────────────────────────────────────────────
    public Task<ApiResult<SectionItem>> CreateSectionAsync(int courseId, string title, int? orderIndex = null) =>
        Send<SectionItem>(HttpMethod.Post, $"api/courses/{courseId}/sections", new { title, orderIndex }, withToken: true);

    public Task<ApiResult<SectionItem>> UpdateSectionAsync(int sectionId, string title, int orderIndex) =>
        Send<SectionItem>(HttpMethod.Put, $"api/sections/{sectionId}", new { title, orderIndex }, withToken: true);

    public Task<ApiResult<object>> ReorderSectionsAsync(int courseId, List<int> sectionIds) =>
        Send<object>(HttpMethod.Put, $"api/courses/{courseId}/sections/reorder", new { sectionIds }, withToken: true);

    public Task<ApiResult<object>> DeleteSectionAsync(int sectionId) =>
        Send<object>(HttpMethod.Delete, $"api/sections/{sectionId}", withToken: true);

    // ── Lessons ───────────────────────────────────────────────────────────────
    public Task<ApiResult<LessonItem>> CreateLessonAsync(
        int sectionId,
        string title,
        string contentType,
        int durationInMinutes,
        string? contentText,
        string? transcriptText,
        bool isPreview) =>
        Send<LessonItem>(HttpMethod.Post, $"api/sections/{sectionId}/lessons",
            new { title, contentType, durationInMinutes, orderIndex = (int?)null, contentText, transcriptText, isPreview }, withToken: true);

    public Task<ApiResult<LessonItem>> UpdateLessonAsync(
        int lessonId,
        string title,
        string contentType,
        int durationInMinutes,
        int orderIndex,
        string? contentText,
        string? transcriptText,
        bool isPreview) =>
        Send<LessonItem>(HttpMethod.Put, $"api/lessons/{lessonId}",
            new { title, contentType, durationInMinutes, orderIndex, contentText, transcriptText, isPreview }, withToken: true);

    public Task<ApiResult<object>> ReorderLessonsAsync(int sectionId, List<int> lessonIds) =>
        Send<object>(HttpMethod.Put, $"api/sections/{sectionId}/lessons/reorder", new { lessonIds }, withToken: true);

    public Task<ApiResult<object>> DeleteLessonAsync(int lessonId) =>
        Send<object>(HttpMethod.Delete, $"api/lessons/{lessonId}", withToken: true);

    // ── Admin Approval ────────────────────────────────────────────────────────
    public Task<ApiResult<Paged<Course>>> PendingCoursesAsync(int page = 1, int pageSize = 12) =>
        Send<Paged<Course>>(HttpMethod.Get, $"api/admin/courses/pending?page={page}&pageSize={pageSize}", withToken: true);

    public Task<ApiResult<Course>> ApproveCourseAsync(int courseId) =>
        Send<Course>(HttpMethod.Post, $"api/admin/courses/{courseId}/approve", withToken: true);

    public Task<ApiResult<Course>> RejectCourseAsync(int courseId, string reason) =>
        Send<Course>(HttpMethod.Post, $"api/admin/courses/{courseId}/reject", new { reason }, withToken: true);
}
