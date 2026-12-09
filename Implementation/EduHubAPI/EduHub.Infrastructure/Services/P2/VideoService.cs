using EduHub.Application.Abstractions;
using EduHub.Application.Common;
using EduHub.Application.Dtos.P2Dtos;
using EduHub.Application.Persistence;
using EduHub.Application.Services;
using EduHub.Domain.Entities.CourseManagment;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace EduHub.Infrastructure.Services.P2;

/// <summary>
/// Controls lesson video storage and enforces course ownership and content access.
/// </summary>
public sealed class VideoService(IUnitOfWork unitOfWork, ICurrentUserService currentUser, IEnrollmentAccess enrollmentAccess, IBlobStorage blobStorage, IOptions<BlobOptions> options) : IVideoService
{
    private static readonly HashSet<string> Allowed = new(StringComparer.OrdinalIgnoreCase){".mp4",".webm"};
    /// <summary>
    /// Validates and uploads an MP4 or WebM lesson video.
    /// </summary>
    public async Task<Result<VideoResponse>> UploadAsync(int lessonId, Stream content, string fileName, string contentType, long size, CancellationToken ct = default)
    {
        if(currentUser.UserId is not int userId)return Result<VideoResponse>.Fail(Errors.Unauthorized);
        var lesson=await unitOfWork.Repository<Lesson>().GetByIdAsync(lessonId,ct);
        if(lesson is null)return Result<VideoResponse>.Fail(ErrorType.NotFound,"Lesson not found.");
        var info=await unitOfWork.Repository<Module>().Query().Where(m=>m.Id==lesson.ModuleId).Select(m=>new{m.CourseId,m.Course.InstructorId}).FirstAsync(ct);
        if(!currentUser.IsAdmin && info.InstructorId!=userId)return Result<VideoResponse>.Fail(Errors.Forbidden);
        var extension=Path.GetExtension(fileName);
        if(!Allowed.Contains(extension))return Result<VideoResponse>.Fail(ErrorType.Validation,"Only MP4 and WebM videos are supported.");
        var maxBytes=options.Value.MaxVideoSizeMb*1024L*1024L;
        if(size<=0||size>maxBytes)return Result<VideoResponse>.Fail(ErrorType.Validation,$"Video must be between 1 byte and {options.Value.MaxVideoSizeMb} MB.");
        var blobName=$"courses/{info.CourseId}/lessons/{lessonId}/{Guid.NewGuid():N}{extension.ToLowerInvariant()}";
        try{await blobStorage.UploadAsync(blobName,content,contentType,ct);}
        catch(Exception ex){return Result<VideoResponse>.Fail(ErrorType.Failure,$"Video storage failed: {ex.Message}");}
        if(!string.IsNullOrWhiteSpace(lesson.VideoBlobName))await blobStorage.DeleteIfExistsAsync(lesson.VideoBlobName,ct);
        lesson.VideoBlobName=blobName;unitOfWork.Repository<Lesson>().Update(lesson);await unitOfWork.SaveChangesAsync(ct);
        return Result<VideoResponse>.Success(new(lessonId,fileName,contentType,size));
    }

    /// <summary>
    /// Deletes the stored video for a lesson owned by the current instructor.
    /// </summary>
    public async Task<Result> DeleteAsync(int lessonId,CancellationToken ct=default)
    {
        if(currentUser.UserId is not int userId)return Result.Fail(Errors.Unauthorized);
        var lesson=await unitOfWork.Repository<Lesson>().GetByIdAsync(lessonId,ct);
        if(lesson is null)return Result.Fail(ErrorType.NotFound,"Lesson not found.");
        var info=await unitOfWork.Repository<Module>().Query().Where(m=>m.Id==lesson.ModuleId).Select(m=>new{m.Course.InstructorId}).FirstAsync(ct);
        if(!currentUser.IsAdmin&&info.InstructorId!=userId)return Result.Fail(Errors.Forbidden);
        if(!string.IsNullOrWhiteSpace(lesson.VideoBlobName))await blobStorage.DeleteIfExistsAsync(lesson.VideoBlobName,ct);
        lesson.VideoBlobName=null;unitOfWork.Repository<Lesson>().Update(lesson);await unitOfWork.SaveChangesAsync(ct);return Result.Success();
    }

    /// <summary>
    /// Returns a temporary playback URL when the caller is allowed to view the lesson.
    /// </summary>
    public async Task<Result<VideoStreamResponse>> GetStreamAsync(int lessonId,CancellationToken ct=default)
    {
        var lesson=await unitOfWork.Repository<Lesson>().Query().Where(l=>l.Id==lessonId).Select(l=>new{l.Id,l.VideoBlobName,l.IsPreview,l.Module.CourseId,l.Module.Course.Status,l.Module.Course.InstructorId}).FirstOrDefaultAsync(ct);
        if(lesson is null||string.IsNullOrWhiteSpace(lesson.VideoBlobName))return Result<VideoStreamResponse>.Fail(ErrorType.NotFound,"Video not found.");
        if (lesson.Status != EduHub.Domain.Enums.CourseStatus.Published
            && !currentUser.IsAdmin && currentUser.UserId != lesson.InstructorId)
            return Result<VideoStreamResponse>.Fail(Errors.Forbidden);
        if(!lesson.IsPreview&&!await enrollmentAccess.HasContentAccessAsync(lesson.CourseId,ct))return Result<VideoStreamResponse>.Fail(Errors.Forbidden);
        var minutes=Math.Clamp(options.Value.SasMinutes,1,60);
        var url=await blobStorage.GetReadUriAsync(lesson.VideoBlobName,TimeSpan.FromMinutes(minutes),ct);
        if(url is null)return Result<VideoStreamResponse>.Fail(ErrorType.NotFound,"Video file not found in storage.");
        return Result<VideoStreamResponse>.Success(new(lessonId,url,DateTime.UtcNow.AddMinutes(minutes)));
    }
}
