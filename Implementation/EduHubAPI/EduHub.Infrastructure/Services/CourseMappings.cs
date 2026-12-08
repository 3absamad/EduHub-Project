using System.Linq.Expressions;
using EduHub.Application.Abstractions;
using EduHub.Application.Dtos.CourseDtos;
using EduHub.Application.Dtos.LessonDtos;
using EduHub.Application.Dtos.SectionDtos;
using EduHub.Domain.Entities.CourseManagment;
using EduHub.Domain.Enums;

namespace EduHub.Infrastructure.Services;

internal static class CourseMappings
{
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
                        l.TranscriptText))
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
                l.TranscriptText))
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
        l.TranscriptText);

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
        l.TranscriptText);
}

internal static class CourseAccessHelper
{
    public static Error? CheckOwnership(int instructorId, ICurrentUserService currentUser)
    {
        if (currentUser.UserId is null)
            return Errors.Unauthorized;

        if (instructorId != currentUser.UserId.Value && !currentUser.IsAdmin)
            return Errors.Forbidden;

        return null;
    }

    public static bool CanViewCourse(CourseStatus status, int instructorId, ICurrentUserService currentUser) =>
        status == CourseStatus.Published
        || instructorId == currentUser.UserId
        || currentUser.IsAdmin;
}
