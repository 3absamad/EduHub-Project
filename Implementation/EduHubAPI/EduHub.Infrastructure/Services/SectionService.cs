using EduHub.Application.Abstractions;
using EduHub.Application.Common;
using EduHub.Application.Dtos.LessonDtos;
using EduHub.Application.Dtos.SectionDtos;
using EduHub.Application.Persistence;
using EduHub.Application.Services;
using EduHub.Domain.Entities.CourseManagment;
using Microsoft.EntityFrameworkCore;

namespace EduHub.Infrastructure.Services;

/// <summary>Unit-of-Work backed implementation of <see cref="ISectionService"/>.</summary>
public sealed class SectionService(IUnitOfWork unitOfWork, ICurrentUserService currentUser, IBlobStorage blobStorage, IEnrollmentAccess enrollmentAccess) : ISectionService
{
    /// <inheritdoc />
    public async Task<Result<IReadOnlyList<GetSectionResponse>>> GetAllByCourseAsync(int courseId, CancellationToken ct = default)
    {
        var courseInfo = await unitOfWork.Repository<Course>()
            .Query()
            .Where(c => c.Id == courseId)
            .Select(c => new { c.Status, c.InstructorId, c.Id })
            .FirstOrDefaultAsync(ct);

        if (courseInfo is null || !CourseAccessHelper.CanViewCourse(courseInfo.Status, courseInfo.InstructorId, currentUser))
            return Result<IReadOnlyList<GetSectionResponse>>.Fail(Errors.Course.NotFound);

        var sections = await unitOfWork.Repository<Module>()
            .Query()
            .Where(m => m.CourseId == courseId)
            .OrderBy(m => m.OrderIndex)
            .Select(CourseMappings.ToSectionResponse)
            .ToListAsync(ct);

        var hasContentAccess = await enrollmentAccess.HasContentAccessAsync(courseId, ct);
        if (!hasContentAccess)
            sections = sections.Select(section => section with
            {
                Lessons = section.Lessons.Select(lesson => lesson.IsPreview
                    ? lesson
                    : lesson with { ContentText = null, TranscriptText = null }).ToList()
            }).ToList();

        return Result<IReadOnlyList<GetSectionResponse>>.Success(sections);
    }

    /// <inheritdoc />
    public async Task<Result<GetSectionResponse>> GetByIdAsync(int sectionId, CancellationToken ct = default)
    {
        var data = await unitOfWork.Repository<Module>()
            .Query()
            .Where(m => m.Id == sectionId)
            .Select(m => new
            {
                m.Course.Status,
                m.Course.InstructorId,
                m.CourseId,
                Section = new GetSectionResponse(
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
                        .ToList())
            })
            .FirstOrDefaultAsync(ct);

        if (data is null || !CourseAccessHelper.CanViewCourse(data.Status, data.InstructorId, currentUser))
            return Result<GetSectionResponse>.Fail(Errors.Section.NotFound);

        var hasContentAccess = await enrollmentAccess.HasContentAccessAsync(data.CourseId, ct);
        var section = !hasContentAccess
            ? data.Section with { Lessons = data.Section.Lessons.Select(lesson => lesson.IsPreview ? lesson : lesson with { ContentText = null, TranscriptText = null }).ToList() }
            : data.Section;
        return Result<GetSectionResponse>.Success(section);
    }

    /// <inheritdoc />
    public async Task<Result<GetSectionResponse>> CreateAsync(int courseId, CreateSectionRequest request, CancellationToken ct = default)
    {
        var courseInfo = await unitOfWork.Repository<Course>()
            .Query()
            .Where(c => c.Id == courseId)
            .Select(c => new { c.InstructorId })
            .FirstOrDefaultAsync(ct);

        if (courseInfo is null)
            return Result<GetSectionResponse>.Fail(Errors.Course.NotFound);

        if (CourseAccessHelper.CheckOwnership(courseInfo.InstructorId, currentUser) is { } authError)
            return Result<GetSectionResponse>.Fail(authError);

        var moduleRepo = unitOfWork.Repository<Module>();
        var nextOrder = request.OrderIndex
            ?? ((await moduleRepo.Query()
                .Where(m => m.CourseId == courseId)
                .MaxAsync(m => (int?)m.OrderIndex, ct)) ?? -1) + 1;

        var section = new Module
        {
            CourseId = courseId,
            Title = request.Title.Trim(),
            OrderIndex = nextOrder
        };

        await moduleRepo.AddAsync(section, ct);
        await unitOfWork.SaveChangesAsync(ct);

        return Result<GetSectionResponse>.Success(new GetSectionResponse(
            section.Id,
            section.CourseId,
            section.Title,
            section.OrderIndex,
            Array.Empty<GetLessonResponse>()));
    }

    /// <inheritdoc />
    public async Task<Result<GetSectionResponse>> UpdateAsync(int sectionId, UpdateSectionRequest request, CancellationToken ct = default)
    {
        var moduleRepo = unitOfWork.Repository<Module>();
        var section = await moduleRepo.GetByIdAsync(sectionId, ct);
        if (section is null)
            return Result<GetSectionResponse>.Fail(Errors.Section.NotFound);

        var instructorId = await unitOfWork.Repository<Course>()
            .Query()
            .Where(c => c.Id == section.CourseId)
            .Select(c => c.InstructorId)
            .FirstAsync(ct);

        if (CourseAccessHelper.CheckOwnership(instructorId, currentUser) is { } authError)
            return Result<GetSectionResponse>.Fail(authError);

        section.Title = request.Title.Trim();
        section.OrderIndex = request.OrderIndex;
        moduleRepo.Update(section);
        await unitOfWork.SaveChangesAsync(ct);

        var lessons = await unitOfWork.Repository<Lesson>()
            .Query()
            .Where(l => l.ModuleId == sectionId)
            .OrderBy(l => l.OrderIndex)
            .Select(CourseMappings.ToLessonResponseExpr)
            .ToListAsync(ct);

        return Result<GetSectionResponse>.Success(new GetSectionResponse(
            section.Id,
            section.CourseId,
            section.Title,
            section.OrderIndex,
            lessons));
    }

    /// <inheritdoc />
    public async Task<Result> ReorderAsync(int courseId, ReorderSectionsRequest request, CancellationToken ct = default)
    {
        var courseInfo = await unitOfWork.Repository<Course>()
            .Query()
            .Where(c => c.Id == courseId)
            .Select(c => new { c.InstructorId })
            .FirstOrDefaultAsync(ct);

        if (courseInfo is null)
            return Result.Fail(Errors.Course.NotFound);

        if (CourseAccessHelper.CheckOwnership(courseInfo.InstructorId, currentUser) is { } authError)
            return Result.Fail(authError);

        var moduleRepo = unitOfWork.Repository<Module>();
        var sections = await moduleRepo.Query()
            .Where(m => m.CourseId == courseId)
            .ToListAsync(ct);

        var sectionMap = sections.ToDictionary(s => s.Id);
        if (sections.Count != request.SectionIds.Count || request.SectionIds.Any(id => !sectionMap.ContainsKey(id)))
            return Result.Fail(Errors.Section.InvalidReorder);

        for (var i = 0; i < request.SectionIds.Count; i++)
        {
            var section = sectionMap[request.SectionIds[i]];
            section.OrderIndex = i;
            moduleRepo.Update(section);
        }

        await unitOfWork.SaveChangesAsync(ct);
        return Result.Success();
    }

    /// <inheritdoc />
    public async Task<Result> DeleteAsync(int sectionId, CancellationToken ct = default)
    {
        var moduleRepo = unitOfWork.Repository<Module>();
        var section = await moduleRepo.GetByIdAsync(sectionId, ct);
        if (section is null)
            return Result.Fail(Errors.Section.NotFound);

        var instructorId = await unitOfWork.Repository<Course>()
            .Query()
            .Where(c => c.Id == section.CourseId)
            .Select(c => c.InstructorId)
            .FirstAsync(ct);

        if (CourseAccessHelper.CheckOwnership(instructorId, currentUser) is { } authError)
            return Result.Fail(authError);

        var videoNames = await unitOfWork.Repository<Lesson>().Query()
            .Where(l => l.ModuleId == sectionId && l.VideoBlobName != null)
            .Select(l => l.VideoBlobName!)
            .ToListAsync(ct);
        foreach (var blobName in videoNames)
            await blobStorage.DeleteIfExistsAsync(blobName, ct);

        moduleRepo.Remove(section);
        await unitOfWork.SaveChangesAsync(ct);

        return Result.Success();
    }
}
