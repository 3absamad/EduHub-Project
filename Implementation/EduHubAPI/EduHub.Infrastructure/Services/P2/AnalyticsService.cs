using EduHub.Application.Abstractions;
using EduHub.Application.Common;
using EduHub.Application.Dtos.P2Dtos;
using EduHub.Application.Persistence;
using EduHub.Application.Services;
using EduHub.Domain.Constants;
using EduHub.Domain.Entities.CourseManagment;
using EduHub.Domain.Entities.Transactions;
using EduHub.Domain.Entities.UserManagment;
using EduHub.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace EduHub.Infrastructure.Services.P2;

/// <summary>
/// Calculates analytics for the signed-in instructor or an administrator.
/// </summary>
public sealed class AnalyticsService(
    IUnitOfWork unitOfWork,
    ICurrentUserService currentUser)
    : EduHub.Application.Services.IAnalyticsService
{
    /// <summary>
    /// Gets the current instructor's course and learner metrics, optionally for one course and date range.
    /// </summary>
    public async Task<Result<InstructorAnalyticsResponse>> GetInstructorAsync(int? courseId, DateTime? from, DateTime? to, CancellationToken ct = default)
    {
        if (currentUser.UserId is not int userId) return Result<InstructorAnalyticsResponse>.Fail(Errors.Unauthorized);
        var courses=unitOfWork.Repository<Course>().Query().Where(c=>c.InstructorId==userId);
        if(courseId.HasValue) courses=courses.Where(c=>c.Id==courseId.Value);
        var ids=await courses.Select(c=>c.Id).ToListAsync(ct);
        if(courseId.HasValue && ids.Count==0) return Result<InstructorAnalyticsResponse>.Fail(ErrorType.NotFound,"Course not found.");
        var enrollments=unitOfWork.Repository<Enrollment>().Query().Where(e=>ids.Contains(e.CourseId));
        if(from.HasValue) enrollments=enrollments.Where(e=>e.EnrollmentDate>=from.Value);
        if(to.HasValue) enrollments=enrollments.Where(e=>e.EnrollmentDate<=to.Value);
        var total=await enrollments.CountAsync(ct);
        var completion=total==0?0:await enrollments.AverageAsync(e=>(double)e.ProgressPercentage,ct);
        var reviews=unitOfWork.Repository<Review>().Query().Where(r=>ids.Contains(r.CourseId));
        if(from.HasValue) reviews=reviews.Where(r=>r.ReviewDate>=from.Value);
        if(to.HasValue) reviews=reviews.Where(r=>r.ReviewDate<=to.Value);
        var reviewCount=await reviews.CountAsync(ct);
        var rating=reviewCount==0?0:await reviews.AverageAsync(r=>(double)r.RatingValue,ct);
        var courseCount=await courses.CountAsync(ct);
        var published=await courses.CountAsync(c=>c.Status==CourseStatus.Published,ct);
        return Result<InstructorAnalyticsResponse>.Success(new(courseCount,published,total,rating,reviewCount,(decimal)Math.Round(completion,2)));
    }

    /// <summary>
    /// Gets platform-wide metrics for an administrator, optionally filtered by date range.
    /// </summary>
    public async Task<Result<AdminAnalyticsResponse>> GetAdminAsync(DateTime? from, DateTime? to, CancellationToken ct = default)
    {
        if(!currentUser.IsAdmin) return Result<AdminAnalyticsResponse>.Fail(Errors.Forbidden);
        var users=unitOfWork.Repository<User>().Query();
        var students=unitOfWork.Repository<Student>().Query();
        var instructors=unitOfWork.Repository<Instructor>().Query();
        var courses=unitOfWork.Repository<Course>().Query();
        var enrollments=unitOfWork.Repository<Enrollment>().Query();
        var reviews=unitOfWork.Repository<Review>().Query();
        if(from.HasValue){enrollments=enrollments.Where(e=>e.EnrollmentDate>=from.Value);reviews=reviews.Where(r=>r.ReviewDate>=from.Value);}
        if(to.HasValue){enrollments=enrollments.Where(e=>e.EnrollmentDate<=to.Value);reviews=reviews.Where(r=>r.ReviewDate<=to.Value);}
        var count=await reviews.CountAsync(ct);
        var avg=count==0?0:await reviews.AverageAsync(r=>(double)r.RatingValue,ct);
        return Result<AdminAnalyticsResponse>.Success(new(await users.CountAsync(ct),await students.CountAsync(ct),await instructors.CountAsync(ct),await courses.CountAsync(ct),await courses.CountAsync(c=>c.Status==CourseStatus.Published,ct),await enrollments.CountAsync(ct),count,avg));
    }
}
