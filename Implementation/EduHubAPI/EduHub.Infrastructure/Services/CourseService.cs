using EduHub.Application.Abstractions;
using EduHub.Application.Common;
using EduHub.Application.Dtos.CourseDtos;
using EduHub.Application.Persistence;
using EduHub.Application.Services;
using EduHub.Domain.Entities.CourseManagment;
using EduHub.Domain.Entities.Transactions;
using EduHub.Domain.Entities.UserManagment;
using EduHub.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace EduHub.Infrastructure.Services;

/// <summary>Unit-of-Work backed implementation of <see cref="ICourseService"/>.</summary>
/// <param name="unitOfWork">The unit-of-work instance.</param>
/// <param name="currentUser">The current-user service.</param>
/// <param name="blobStorage">The blob storage service.</param>
/// <param name="enrollmentAccess">The enrollment access service.</param>
public sealed class CourseService(IUnitOfWork unitOfWork, ICurrentUserService currentUser, IBlobStorage blobStorage, IEnrollmentAccess enrollmentAccess) : ICourseService
{
    /// <inheritdoc />
    public async Task<Result<PagedList<GetCourseResponse>>> SearchAsync(CourseFilterRequest filter, CancellationToken ct = default)
    {
        var query = unitOfWork.Repository<Course>()
            .Query()
            .Where(c => c.Status == CourseStatus.Published);

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var term = filter.Search.Trim();
            query = query.Where(c => c.Title.Contains(term) || c.Description.Contains(term));
        }

        if (filter.CategoryId.HasValue)
            query = query.Where(c => c.SubCategory.CategoryId == filter.CategoryId.Value);

        if (filter.SubCategoryId.HasValue)
            query = query.Where(c => c.SubCategoryId == filter.SubCategoryId.Value);

        if (filter.MinPrice.HasValue)
            query = query.Where(c => c.Price >= filter.MinPrice.Value);

        if (filter.MaxPrice.HasValue)
            query = query.Where(c => c.Price <= filter.MaxPrice.Value);

        if (filter.Level.HasValue)
            query = query.Where(c => c.Level == filter.Level.Value);

        if (filter.MinRating.HasValue && filter.MinRating.Value > 0)
        {
            var minRating = filter.MinRating.Value;
            query = query.Where(c => c.Reviews.Any() && c.Reviews.Average(r => (double)r.RatingValue) >= minRating);
        }

        query = filter.SortBy?.Trim().ToLowerInvariant() switch
        {
            "price_asc" => query.OrderBy(c => c.Price).ThenByDescending(c => c.PublishedAt ?? c.CreatedAt),
            "price_desc" => query.OrderByDescending(c => c.Price).ThenByDescending(c => c.PublishedAt ?? c.CreatedAt),
            "rating" => query
                .OrderByDescending(c => c.Reviews.Any() ? c.Reviews.Average(r => (double)r.RatingValue) : 0)
                .ThenByDescending(c => c.Reviews.Count),
            _ => query.OrderByDescending(c => c.PublishedAt ?? c.CreatedAt)
        };

        var totalCount = await query.CountAsync(ct);

        var items = await query
            .Skip((filter.Page - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .Select(CourseMappings.ToCourseResponse)
            .ToListAsync(ct);

        return Result<PagedList<GetCourseResponse>>.Success(
            new PagedList<GetCourseResponse>(items, filter.Page, filter.PageSize, totalCount));
    }

    /// <inheritdoc />
    public async Task<Result<GetCourseDetailsResponse>> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var course = await unitOfWork.Repository<Course>()
            .Query()
            .Where(c => c.Id == id)
            .Select(CourseMappings.ToCourseDetailsResponse)
            .FirstOrDefaultAsync(ct);

        if (course is null || !CourseAccessHelper.CanViewCourse(course.Status, course.InstructorId, currentUser))
            return Result<GetCourseDetailsResponse>.Fail(Errors.Course.NotFound);

        var hasContentAccess = await enrollmentAccess.HasContentAccessAsync(id, ct);
        if (!hasContentAccess)
        {
            var safeSections = course.Sections.Select(section => section with
            {
                Lessons = section.Lessons.Select(lesson => lesson.IsPreview
                    ? lesson
                    : lesson with { ContentText = null, TranscriptText = null }).ToList()
            }).ToList();
            course = course with { Sections = safeSections };
        }

        return Result<GetCourseDetailsResponse>.Success(course);
    }

    /// <inheritdoc />
    public async Task<Result<IReadOnlyList<GetCourseResponse>>> GetMineAsync(CancellationToken ct = default)
    {
        if (currentUser.UserId is null)
            return Result<IReadOnlyList<GetCourseResponse>>.Fail(Errors.Unauthorized);

        var instructorId = currentUser.UserId.Value;

        var courses = await unitOfWork.Repository<Course>()
            .Query()
            .Where(c => c.InstructorId == instructorId)
            .OrderByDescending(c => c.CreatedAt)
            .Select(CourseMappings.ToCourseResponse)
            .ToListAsync(ct);

        return Result<IReadOnlyList<GetCourseResponse>>.Success(courses);
    }

    /// <inheritdoc />
    public async Task<Result<GetCourseResponse>> CreateAsync(CreateCourseRequest request, CancellationToken ct = default)
    {
        if (currentUser.UserId is null)
            return Result<GetCourseResponse>.Fail(Errors.Unauthorized);

        var instructorId = currentUser.UserId.Value;

        if (!await unitOfWork.Repository<Instructor>().Query().AnyAsync(i => i.InstructorId == instructorId, ct))
            return Result<GetCourseResponse>.Fail(Errors.Course.InstructorProfileMissing);

        if (!await unitOfWork.Repository<SubCategory>().Query().AnyAsync(sc => sc.Id == request.SubCategoryId, ct))
            return Result<GetCourseResponse>.Fail(Errors.Course.SubCategoryNotFound);

        var course = new Course
        {
            Title = request.Title.Trim(),
            Description = request.Description.Trim(),
            ThumbnailUrl = string.IsNullOrWhiteSpace(request.ThumbnailUrl) ? null : request.ThumbnailUrl.Trim(),
            Price = request.Price,
            Level = request.Level,
            Status = CourseStatus.Draft,
            InstructorId = instructorId,
            SubCategoryId = request.SubCategoryId,
            CreatedAt = DateTime.UtcNow
        };

        await unitOfWork.Repository<Course>().AddAsync(course, ct);
        await unitOfWork.SaveChangesAsync(ct);

        var created = await unitOfWork.Repository<Course>()
            .Query()
            .Where(c => c.Id == course.Id)
            .Select(CourseMappings.ToCourseResponse)
            .FirstAsync(ct);

        return Result<GetCourseResponse>.Success(created);
    }

    /// <inheritdoc />
    public async Task<Result<GetCourseResponse>> UpdateAsync(int id, UpdateCourseRequest request, CancellationToken ct = default)
    {
        var courseRepo = unitOfWork.Repository<Course>();
        var course = await courseRepo.GetByIdAsync(id, ct);
        if (course is null)
            return Result<GetCourseResponse>.Fail(Errors.Course.NotFound);

        if (CourseAccessHelper.CheckOwnership(course.InstructorId, currentUser) is { } authError)
            return Result<GetCourseResponse>.Fail(authError);

        if (request.SubCategoryId != course.SubCategoryId
            && !await unitOfWork.Repository<SubCategory>().Query().AnyAsync(sc => sc.Id == request.SubCategoryId, ct))
        {
            return Result<GetCourseResponse>.Fail(Errors.Course.SubCategoryNotFound);
        }

        course.Title = request.Title.Trim();
        course.Description = request.Description.Trim();
        course.Price = request.Price;
        course.Level = request.Level;
        course.SubCategoryId = request.SubCategoryId;
        course.ThumbnailUrl = string.IsNullOrWhiteSpace(request.ThumbnailUrl) ? null : request.ThumbnailUrl.Trim();

        courseRepo.Update(course);
        await unitOfWork.SaveChangesAsync(ct);

        var updated = await courseRepo
            .Query()
            .Where(c => c.Id == id)
            .Select(CourseMappings.ToCourseResponse)
            .FirstAsync(ct);

        return Result<GetCourseResponse>.Success(updated);
    }

    /// <inheritdoc />
    public async Task<Result<GetCourseResponse>> SubmitForApprovalAsync(int id, CancellationToken ct = default)
    {
        var courseRepo = unitOfWork.Repository<Course>();
        var course = await courseRepo.GetByIdAsync(id, ct);
        if (course is null)
            return Result<GetCourseResponse>.Fail(Errors.Course.NotFound);

        if (CourseAccessHelper.CheckOwnership(course.InstructorId, currentUser) is { } authError)
            return Result<GetCourseResponse>.Fail(authError);

        if (course.Status is not (CourseStatus.Draft or CourseStatus.Rejected))
            return Result<GetCourseResponse>.Fail(Errors.Course.InvalidStatusTransition);

        var missing = new List<string>();
        if (string.IsNullOrWhiteSpace(course.Description))
            missing.Add("Course description");
        if (string.IsNullOrWhiteSpace(course.ThumbnailUrl))
            missing.Add("Thumbnail URL");
        if (course.Price < 0)
            missing.Add("Valid non-negative price");

        var sectionCount = await unitOfWork.Repository<Module>()
            .Query()
            .CountAsync(m => m.CourseId == id, ct);

        if (sectionCount == 0)
            missing.Add("At least one section");

        var lessonCount = await unitOfWork.Repository<Lesson>()
            .Query()
            .CountAsync(l => l.Module.CourseId == id, ct);

        if (lessonCount == 0)
            missing.Add("At least one lesson");

        if (missing.Count > 0)
            return Result<GetCourseResponse>.Fail(Errors.Course.NotReadyForSubmission(missing));

        course.Status = CourseStatus.PendingApproval;
        course.RejectionReason = null;

        courseRepo.Update(course);
        await unitOfWork.SaveChangesAsync(ct);

        var submitted = await courseRepo
            .Query()
            .Where(c => c.Id == id)
            .Select(CourseMappings.ToCourseResponse)
            .FirstAsync(ct);

        return Result<GetCourseResponse>.Success(submitted);
    }

    /// <inheritdoc />
    public async Task<Result> DeleteAsync(int id, CancellationToken ct = default)
    {
        var courseRepo = unitOfWork.Repository<Course>();
        var course = await courseRepo.GetByIdAsync(id, ct);
        if (course is null)
            return Result.Fail(Errors.Course.NotFound);

        if (CourseAccessHelper.CheckOwnership(course.InstructorId, currentUser) is { } authError)
            return Result.Fail(authError);

        if (await unitOfWork.Repository<Enrollment>().Query().AnyAsync(e => e.CourseId == id, ct))
            return Result.Fail(Errors.Course.CannotDeleteWithEnrollments);

        var videoNames = await unitOfWork.Repository<Lesson>().Query()
            .Where(l => l.Module.CourseId == id && l.VideoBlobName != null)
            .Select(l => l.VideoBlobName!)
            .ToListAsync(ct);
        foreach (var blobName in videoNames)
            await blobStorage.DeleteIfExistsAsync(blobName, ct);

        courseRepo.Remove(course);
        await unitOfWork.SaveChangesAsync(ct);

        return Result.Success();
    }
}
