using EduHub.Application.Dtos.SectionDtos;

namespace EduHub.Application.Dtos.CourseDtos;

/// <summary>Detailed response representation of a course including ordered sections and lessons.</summary>
/// <param name="Id">The course identifier.</param>
/// <param name="Title">The course title.</param>
/// <param name="Description">The course description.</param>
/// <param name="ThumbnailUrl">The thumbnail image URL, if any.</param>
/// <param name="Price">The course price.</param>
/// <param name="Level">The course difficulty level.</param>
/// <param name="Status">The current publication status.</param>
/// <param name="InstructorId">The instructor identifier.</param>
/// <param name="InstructorName">The instructor's full name.</param>
/// <param name="SubCategoryId">The subcategory identifier.</param>
/// <param name="SubCategoryName">The subcategory name.</param>
/// <param name="CategoryName">The parent category name.</param>
/// <param name="AverageRating">The average student rating (0 if unrated).</param>
/// <param name="RatingCount">The total number of reviews.</param>
/// <param name="CreatedAt">The UTC timestamp when the course was created.</param>
/// <param name="PublishedAt">The UTC timestamp when the course was published, if applicable.</param>
/// <param name="Sections">Ordered sections (modules) and their lessons.</param>
/// <param name="RejectionReason">The admin rejection reason if the course was rejected.</param>
public sealed record GetCourseDetailsResponse(
    int Id,
    string Title,
    string Description,
    string? ThumbnailUrl,
    decimal Price,
    CourseLevel Level,
    CourseStatus Status,
    int InstructorId,
    string InstructorName,
    int SubCategoryId,
    string SubCategoryName,
    string CategoryName,
    double AverageRating,
    int RatingCount,
    DateTime CreatedAt,
    DateTime? PublishedAt,
    IReadOnlyList<GetSectionResponse> Sections,
    string? RejectionReason = null);
