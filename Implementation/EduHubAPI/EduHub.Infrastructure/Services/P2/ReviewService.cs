using EduHub.Application.Abstractions;
using EduHub.Application.Common;
using EduHub.Application.Dtos.P2Dtos;
using EduHub.Application.Persistence;
using EduHub.Application.Services;
using EduHub.Domain.Entities.Transactions;
using Microsoft.EntityFrameworkCore;

namespace EduHub.Infrastructure.Services.P2;

/// <summary>
/// Manages course reviews and calculates course rating summaries.
/// </summary>
public sealed class ReviewService(IUnitOfWork unitOfWork, ICurrentUserService currentUser, IEnrollmentAccess enrollmentAccess) : IReviewService
{
    /// <summary>
    /// Creates a review for an eligible enrolled student.
    /// </summary>
    public async Task<Result<ReviewResponse>> CreateAsync(int courseId, ReviewRequest request, CancellationToken ct = default)
    {
        if (currentUser.UserId is not int userId) return Result<ReviewResponse>.Fail(Errors.Unauthorized);
        if (request.RatingValue is < 1 or > 5 || string.IsNullOrWhiteSpace(request.Comment) || request.Comment.Length > 1000)
            return Result<ReviewResponse>.Fail(ErrorType.Validation, "Rating must be 1-5 and comment must contain 1-1000 characters.");
        if (!await enrollmentAccess.IsEnrolledStudentAsync(userId, courseId, ct))
            return Result<ReviewResponse>.Fail(Errors.Forbidden);
        var enrollment = await unitOfWork.Repository<Enrollment>().Query()
            .FirstOrDefaultAsync(e => e.StudentId == userId && e.CourseId == courseId, ct);
        var minimum = 10m;
        if (enrollment is null || enrollment.ProgressPercentage < minimum)
            return Result<ReviewResponse>.Fail(ErrorType.Forbidden, "Complete at least 10% of the course before reviewing.");
        var exists = await unitOfWork.Repository<Review>().Query().AnyAsync(r => r.CourseId == courseId && r.StudentId == userId, ct);
        if (exists) return Result<ReviewResponse>.Fail(ErrorType.Conflict, "You have already reviewed this course.");
        var review = new Review { CourseId = courseId, StudentId = userId, RatingValue = request.RatingValue, Comment = request.Comment.Trim(), ReviewDate = DateTime.UtcNow };
        await unitOfWork.Repository<Review>().AddAsync(review, ct);
        await unitOfWork.SaveChangesAsync(ct);
        return await GetResponse(review.ReviewId, ct);
    }

    /// <summary>
    /// Updates a review when requested by its author or an administrator.
    /// </summary>
    public async Task<Result<ReviewResponse>> UpdateAsync(int id, ReviewRequest request, CancellationToken ct = default)
    {
        if (currentUser.UserId is not int userId) return Result<ReviewResponse>.Fail(Errors.Unauthorized);
        var review = await unitOfWork.Repository<Review>().GetByIdAsync(id, ct);
        if (review is null) return Result<ReviewResponse>.Fail(ErrorType.NotFound, "Review not found.");
        if (review.StudentId != userId && !currentUser.IsAdmin) return Result<ReviewResponse>.Fail(Errors.Forbidden);
        if (request.RatingValue is < 1 or > 5 || string.IsNullOrWhiteSpace(request.Comment) || request.Comment.Length > 1000)
            return Result<ReviewResponse>.Fail(ErrorType.Validation, "Rating must be 1-5 and comment must contain 1-1000 characters.");
        review.RatingValue = request.RatingValue; review.Comment = request.Comment.Trim(); review.ReviewDate = DateTime.UtcNow;
        unitOfWork.Repository<Review>().Update(review); await unitOfWork.SaveChangesAsync(ct);
        return await GetResponse(id, ct);
    }

    /// <summary>
    /// Deletes a review when requested by its author or an administrator.
    /// </summary>
    public async Task<Result> DeleteAsync(int id, CancellationToken ct = default)
    {
        if (currentUser.UserId is not int userId) return Result.Fail(Errors.Unauthorized);
        var review = await unitOfWork.Repository<Review>().GetByIdAsync(id, ct);
        if (review is null) return Result.Fail(ErrorType.NotFound, "Review not found.");
        if (review.StudentId != userId && !currentUser.IsAdmin) return Result.Fail(Errors.Forbidden);
        unitOfWork.Repository<Review>().Remove(review); await unitOfWork.SaveChangesAsync(ct); return Result.Success();
    }

    /// <summary>
    /// Gets paginated course reviews and their rating aggregates.
    /// </summary>
    public async Task<Result<ReviewSummaryResponse>> GetByCourseAsync(int courseId, int page, int pageSize, CancellationToken ct = default)
    {
        if (page < 1 || pageSize is < 1 or > 50) return Result<ReviewSummaryResponse>.Fail(ErrorType.Validation, "Invalid pagination values.");
        var query = unitOfWork.Repository<Review>().Query().Where(r => r.CourseId == courseId);
        var count = await query.CountAsync(ct);
        var avg = count == 0 ? 0 : await query.AverageAsync(r => (double)r.RatingValue, ct);
        var dist = await query.GroupBy(r => r.RatingValue).Select(g => new { Rating = g.Key, Count = g.Count() }).ToDictionaryAsync(x => x.Rating, x => x.Count, ct);
        var rows = await query.OrderByDescending(r => r.ReviewDate).Skip((page-1)*pageSize).Take(pageSize)
            .Select(r => new ReviewResponse(r.ReviewId,r.CourseId,r.StudentId,r.Student.User.FirstName+" "+r.Student.User.LastName,r.RatingValue,r.Comment,r.ReviewDate)).ToListAsync(ct);
        return Result<ReviewSummaryResponse>.Success(new(avg,count,dist,rows,page,pageSize,count));
    }

    /// <summary>
    /// Gets the current student's review for a course.
    /// </summary>
    public async Task<Result<ReviewResponse>> GetMineAsync(int courseId, CancellationToken ct = default)
    {
        if (currentUser.UserId is not int userId) return Result<ReviewResponse>.Fail(Errors.Unauthorized);
        var id = await unitOfWork.Repository<Review>().Query().Where(r=>r.CourseId==courseId && r.StudentId==userId).Select(r=>(int?)r.ReviewId).FirstOrDefaultAsync(ct);
        return id is null ? Result<ReviewResponse>.Fail(ErrorType.NotFound,"Review not found.") : await GetResponse(id.Value,ct);
    }

    private async Task<Result<ReviewResponse>> GetResponse(int id,CancellationToken ct)
    {
        var item=await unitOfWork.Repository<Review>().Query().Where(r=>r.ReviewId==id)
            .Select(r=>new ReviewResponse(r.ReviewId,r.CourseId,r.StudentId,r.Student.User.FirstName+" "+r.Student.User.LastName,r.RatingValue,r.Comment,r.ReviewDate)).FirstOrDefaultAsync(ct);
        return item is null ? Result<ReviewResponse>.Fail(ErrorType.NotFound,"Review not found.") : Result<ReviewResponse>.Success(item);
    }
}
