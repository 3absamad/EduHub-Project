using EduHub.Application.Abstractions;
using EduHub.Application.Common.Result;
using EduHub.Application.Dtos.LessonDtos;
using EduHub.Application.Persistence;
using EduHub.Application.Services;
using EduHub.Domain.Entities.CourseManagment;
using Microsoft.EntityFrameworkCore;

namespace EduHub.Infrastructure.Services;

/// <summary>Unit-of-Work backed implementation of <see cref="ILessonService"/>.</summary>
public sealed class LessonService(IUnitOfWork unitOfWork, ICurrentUserService currentUser) : ILessonService
{
    /// <inheritdoc />
    public async Task<Result<IReadOnlyList<GetLessonResponse>>> GetAllBySectionAsync(int sectionId, CancellationToken ct = default)
    {
        var sectionInfo = await unitOfWork.Repository<Module>()
            .Query()
            .Where(m => m.Id == sectionId)
            .Select(m => new { m.Course.Status, m.Course.InstructorId })
            .FirstOrDefaultAsync(ct);

        if (sectionInfo is null || !CourseAccessHelper.CanViewCourse(sectionInfo.Status, sectionInfo.InstructorId, currentUser))
            return Result<IReadOnlyList<GetLessonResponse>>.Fail(Errors.Section.NotFound);

        var lessons = await unitOfWork.Repository<Lesson>()
            .Query()
            .Where(l => l.ModuleId == sectionId)
            .OrderBy(l => l.OrderIndex)
            .Select(CourseMappings.ToLessonResponseExpr)
            .ToListAsync(ct);

        return Result<IReadOnlyList<GetLessonResponse>>.Success(lessons);
    }

    /// <inheritdoc />
    public async Task<Result<GetLessonResponse>> GetByIdAsync(int lessonId, CancellationToken ct = default)
    {
        var data = await unitOfWork.Repository<Lesson>()
            .Query()
            .Where(l => l.Id == lessonId)
            .Select(l => new
            {
                l.Module.Course.Status,
                l.Module.Course.InstructorId,
                Lesson = new GetLessonResponse(
                    l.Id,
                    l.ModuleId,
                    l.Title,
                    l.ContentType,
                    l.DurationInMinutes,
                    l.OrderIndex,
                    l.IsPreview,
                    !string.IsNullOrEmpty(l.VideoBlobName),
                    l.ContentText,
                    l.TranscriptText)
            })
            .FirstOrDefaultAsync(ct);

        if (data is null || !CourseAccessHelper.CanViewCourse(data.Status, data.InstructorId, currentUser))
            return Result<GetLessonResponse>.Fail(Errors.Lesson.NotFound);

        return Result<GetLessonResponse>.Success(data.Lesson);
    }

    /// <inheritdoc />
    public async Task<Result<GetLessonResponse>> CreateAsync(int sectionId, CreateLessonRequest request, CancellationToken ct = default)
    {
        var sectionInfo = await unitOfWork.Repository<Module>()
            .Query()
            .Where(m => m.Id == sectionId)
            .Select(m => new { m.Course.InstructorId })
            .FirstOrDefaultAsync(ct);

        if (sectionInfo is null)
            return Result<GetLessonResponse>.Fail(Errors.Section.NotFound);

        if (CourseAccessHelper.CheckOwnership(sectionInfo.InstructorId, currentUser) is { } authError)
            return Result<GetLessonResponse>.Fail(authError);

        var lessonRepo = unitOfWork.Repository<Lesson>();
        var nextOrder = request.OrderIndex
            ?? ((await lessonRepo.Query()
                .Where(l => l.ModuleId == sectionId)
                .MaxAsync(l => (int?)l.OrderIndex, ct)) ?? -1) + 1;

        var lesson = new Lesson
        {
            ModuleId = sectionId,
            Title = request.Title.Trim(),
            ContentType = request.ContentType.Trim(),
            DurationInMinutes = request.DurationInMinutes,
            OrderIndex = nextOrder,
            ContentText = request.ContentText,
            TranscriptText = request.TranscriptText,
            IsPreview = request.IsPreview
        };

        await lessonRepo.AddAsync(lesson, ct);
        await unitOfWork.SaveChangesAsync(ct);

        return Result<GetLessonResponse>.Success(CourseMappings.ToLessonResponse(lesson));
    }

    /// <inheritdoc />
    public async Task<Result<GetLessonResponse>> UpdateAsync(int lessonId, UpdateLessonRequest request, CancellationToken ct = default)
    {
        var lessonRepo = unitOfWork.Repository<Lesson>();
        var lesson = await lessonRepo.GetByIdAsync(lessonId, ct);
        if (lesson is null)
            return Result<GetLessonResponse>.Fail(Errors.Lesson.NotFound);

        var instructorId = await unitOfWork.Repository<Module>()
            .Query()
            .Where(m => m.Id == lesson.ModuleId)
            .Select(m => m.Course.InstructorId)
            .FirstAsync(ct);

        if (CourseAccessHelper.CheckOwnership(instructorId, currentUser) is { } authError)
            return Result<GetLessonResponse>.Fail(authError);

        lesson.Title = request.Title.Trim();
        lesson.ContentType = request.ContentType.Trim();
        lesson.DurationInMinutes = request.DurationInMinutes;
        lesson.OrderIndex = request.OrderIndex;
        lesson.ContentText = request.ContentText;
        lesson.TranscriptText = request.TranscriptText;
        lesson.IsPreview = request.IsPreview;

        lessonRepo.Update(lesson);
        await unitOfWork.SaveChangesAsync(ct);

        return Result<GetLessonResponse>.Success(CourseMappings.ToLessonResponse(lesson));
    }

    /// <inheritdoc />
    public async Task<Result> ReorderAsync(int sectionId, ReorderLessonsRequest request, CancellationToken ct = default)
    {
        var sectionInfo = await unitOfWork.Repository<Module>()
            .Query()
            .Where(m => m.Id == sectionId)
            .Select(m => new { m.Course.InstructorId })
            .FirstOrDefaultAsync(ct);

        if (sectionInfo is null)
            return Result.Fail(Errors.Section.NotFound);

        if (CourseAccessHelper.CheckOwnership(sectionInfo.InstructorId, currentUser) is { } authError)
            return Result.Fail(authError);

        var lessonRepo = unitOfWork.Repository<Lesson>();
        var lessons = await lessonRepo.Query()
            .Where(l => l.ModuleId == sectionId)
            .ToListAsync(ct);

        var lessonMap = lessons.ToDictionary(l => l.Id);
        if (lessons.Count != request.LessonIds.Count || request.LessonIds.Any(id => !lessonMap.ContainsKey(id)))
            return Result.Fail(Errors.Lesson.InvalidReorder);

        for (var i = 0; i < request.LessonIds.Count; i++)
        {
            var lesson = lessonMap[request.LessonIds[i]];
            lesson.OrderIndex = i;
            lessonRepo.Update(lesson);
        }

        await unitOfWork.SaveChangesAsync(ct);
        return Result.Success();
    }

    /// <inheritdoc />
    public async Task<Result> DeleteAsync(int lessonId, CancellationToken ct = default)
    {
        var lessonRepo = unitOfWork.Repository<Lesson>();
        var lesson = await lessonRepo.GetByIdAsync(lessonId, ct);
        if (lesson is null)
            return Result.Fail(Errors.Lesson.NotFound);

        var instructorId = await unitOfWork.Repository<Module>()
            .Query()
            .Where(m => m.Id == lesson.ModuleId)
            .Select(m => m.Course.InstructorId)
            .FirstAsync(ct);

        if (CourseAccessHelper.CheckOwnership(instructorId, currentUser) is { } authError)
            return Result.Fail(authError);

        lessonRepo.Remove(lesson);
        await unitOfWork.SaveChangesAsync(ct);

        return Result.Success();
    }
}
