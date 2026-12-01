namespace EduHub.Application.Dtos.CourseDtos;

/// <summary>Request payload for updating an existing course.</summary>
/// <param name="Title">The updated course title.</param>
/// <param name="Description">The updated course description.</param>
/// <param name="Price">The updated course price (0 for free courses).</param>
/// <param name="Level">The updated difficulty level.</param>
/// <param name="SubCategoryId">The updated subcategory identifier.</param>
/// <param name="ThumbnailUrl">Optional updated thumbnail image URL.</param>
public sealed record UpdateCourseRequest(
    string Title,
    string Description,
    decimal Price,
    CourseLevel Level,
    int SubCategoryId,
    string? ThumbnailUrl);
