using EduHub.Application.Abstractions;
using EduHub.Application.Common.Result;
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
public sealed class CourseService(IUnitOfWork unitOfWork, ICurrentUserService currentUser) : ICourseService
{
    /// <inheritdoc />
    public async Task<Result<IReadOnlyList<GetCourseResponse>>> GetAllAsync(CancellationToken ct = default)
    {
        var courses = await unitOfWork.Repository<Course>()
            .Query()
            .Where(c => c.Status == CourseStatus.Published)
            .OrderByDescending(c => c.CreatedAt)
            .Select(CourseMappings.ToCourseResponse)
            .ToListAsync(ct);

        return Result<IReadOnlyList<GetCourseResponse>>.Success(courses);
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

        courseRepo.Remove(course);
        await unitOfWork.SaveChangesAsync(ct);

        return Result.Success();
    }
}
