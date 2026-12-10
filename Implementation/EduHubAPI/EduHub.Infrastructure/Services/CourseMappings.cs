using System.Linq.Expressions;
using EduHub.Application.Abstractions;
using EduHub.Application.Dtos.CourseDtos;
using EduHub.Application.Dtos.LessonDtos;
using EduHub.Application.Dtos.SectionDtos;
using EduHub.Domain.Entities.CourseManagment;
using EduHub.Domain.Enums;

namespace EduHub.Infrastructure.Services;

/// <summary>Provides expression and method mappings from domain courses to application responses.</summary>
internal static class CourseMappings
{
    /// <summary>Maps a course to its summary response.</summary>
    public static readonly Expression<Func<Course, GetCourseResponse>> ToCourseResponse = c => new GetCourseResponse(
        c.Id,
        c.Title,
        c.Description,
        c.ThumbnailUrl,
        c.Price,
        c.Level,
        c.Status,
        c.InstructorId,
        (c.Instructor.User.FirstName + " " + c.Instructor.User.LastName).Trim(),
        c.SubCategoryId,
        c.SubCategory.Name,
        c.SubCategory.Category.Name,
        c.Reviews.Any() ? Math.Round(c.Reviews.Average(r => (double)r.RatingValue), 2) : 0,
        c.Reviews.Count,
        c.CreatedAt,
        c.PublishedAt,
        c.RejectionReason);

    public static readonly Expression<Func<Course, GetCourseDetailsResponse>> ToCourseDetailsResponse = c => new GetCourseDetailsResponse(
        c.Id,
        c.Title,
        c.Description,
        c.ThumbnailUrl,
        c.Price,
        c.Level,
        c.Status,
        c.InstructorId,
        (c.Instructor.User.FirstName + " " + c.Instructor.User.LastName).Trim(),
        c.SubCategoryId,
        c.SubCategory.Name,
        c.SubCategory.Category.Name,
        c.Reviews.Any() ? Math.Round(c.Reviews.Average(r => (double)r.RatingValue), 2) : 0,
        c.Reviews.Count,
        c.CreatedAt,
        c.PublishedAt,
        c.Modules
            .OrderBy(m => m.OrderIndex)
            .Select(m => new GetSectionResponse(
                m.Id,
                m.CourseId,
                m.Title,
                m.OrderIndex,
                m.Lessons
                    .OrderBy(l => l.OrderIndex)
                    .Select(l => new GetLessonResponse(
                        l.Id,
                        l.ModuleId,
                        l.Title,
                        l.ContentType,
                        l.DurationInMinutes,
                        l.OrderIndex,
                        l.IsPreview,
                        !string.IsNullOrEmpty(l.VideoBlobName),
                        l.ContentText,
                        l.TranscriptText,
                        l.Quizzes.Select(q => (int?)q.Id).FirstOrDefault()))
                    .ToList()))
            .ToList(),
        c.RejectionReason);

    public static readonly Expression<Func<Module, GetSectionResponse>> ToSectionResponse = m => new GetSectionResponse(
        m.Id,
        m.CourseId,
        m.Title,
        m.OrderIndex,
        m.Lessons
            .OrderBy(l => l.OrderIndex)
            .Select(l => new GetLessonResponse(
                l.Id,
                l.ModuleId,
                l.Title,
                l.ContentType,
                l.DurationInMinutes,
                l.OrderIndex,
                l.IsPreview,
                !string.IsNullOrEmpty(l.VideoBlobName),
                l.ContentText,
                l.TranscriptText,
                l.Quizzes.Select(q => (int?)q.Id).FirstOrDefault()))
            .ToList());

    public static readonly Expression<Func<Lesson, GetLessonResponse>> ToLessonResponseExpr = l => new GetLessonResponse(
        l.Id,
        l.ModuleId,
        l.Title,
        l.ContentType,
        l.DurationInMinutes,
        l.OrderIndex,
        l.IsPreview,
        !string.IsNullOrEmpty(l.VideoBlobName),
        l.ContentText,
        l.TranscriptText,
        l.Quizzes.Select(q => (int?)q.Id).FirstOrDefault());

    /// <summary>Maps a lesson instance to a lesson response.</summary>
    public static GetLessonResponse ToLessonResponse(Lesson l) => new(
        l.Id,
        l.ModuleId,
        l.Title,
        l.ContentType,
        l.DurationInMinutes,
        l.OrderIndex,
        l.IsPreview,
        !string.IsNullOrEmpty(l.VideoBlobName),
        l.ContentText,
        l.TranscriptText,
        l.Quizzes.Select(q => (int?)q.Id).FirstOrDefault());
}

internal static class CourseAccessHelper
{
    /// <summary>Checks whether the current user may manage an instructor-owned resource.</summary>
    public static Error? CheckOwnership(int instructorId, ICurrentUserService currentUser)
    {
        if (currentUser.UserId is null)
            return Errors.Unauthorized;

        if (instructorId != currentUser.UserId.Value && !currentUser.IsAdmin)
            return Errors.Forbidden;

        return null;
    }

    /// <summary>Determines whether the current user may view a course.</summary>
    public static bool CanViewCourse(CourseStatus status, int instructorId, ICurrentUserService currentUser) =>
        status == CourseStatus.Published
        || instructorId == currentUser.UserId
        || currentUser.IsAdmin;
}
