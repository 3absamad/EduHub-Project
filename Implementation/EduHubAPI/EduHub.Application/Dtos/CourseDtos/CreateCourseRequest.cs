namespace EduHub.Application.Dtos.CourseDtos;

/// <summary>Request payload for creating a new course in Draft status.</summary>
/// <param name="Title">The course title.</param>
/// <param name="Description">The course description.</param>
/// <param name="Price">The course price (0 for free courses).</param>
/// <param name="Level">The target difficulty level.</param>
/// <param name="SubCategoryId">The subcategory identifier.</param>
/// <param name="ThumbnailUrl">Optional URL to the course thumbnail image.</param>
public sealed record CreateCourseRequest(
    string Title,
    string Description,
    decimal Price,
    CourseLevel Level,
    int SubCategoryId,
    string? ThumbnailUrl);
