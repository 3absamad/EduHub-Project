using EduHub.Application.Common;
using EduHub.Application.Dtos.CouponDtos;
using EduHub.Application.Persistence;
using EduHub.Application.Services;
using EduHub.Domain.Entities.CourseManagment;
using EduHub.Domain.Entities.Transactions;
using Microsoft.EntityFrameworkCore;

namespace EduHub.Infrastructure.Services;

/// <summary>Unit-of-Work backed implementation of <see cref="ICouponService"/>.</summary>
/// <param name="unitOfWork">The unit-of-work instance.</param>
public sealed class CouponService(IUnitOfWork unitOfWork) : ICouponService
{
    /// <inheritdoc />
    public async Task<Result<CouponValidationResponse>> ValidateAsync(ValidateCouponRequest request, CancellationToken ct = default)
    {
        var course = await unitOfWork.Repository<Course>()
            .Query()
            .Where(c => c.Id == request.CourseId)
            .Select(c => new { c.Id, c.Price })
            .FirstOrDefaultAsync(ct);

        if (course is null)
            return Result<CouponValidationResponse>.Fail(Errors.Enrollment.CourseNotFound);

        var normalizedCode = request.Code.Trim().ToUpperInvariant();
        var coupon = await unitOfWork.Repository<Coupon>()
            .Query()
            .FirstOrDefaultAsync(c => c.Code == normalizedCode, ct);

        var calc = PricingCalculator.Calculate(course.Price, coupon, course.Id, DateTime.UtcNow);

        return Result<CouponValidationResponse>.Success(new CouponValidationResponse(
            calc.Valid,
            calc.Reason,
            calc.Valid ? coupon!.Id : null,
            calc.Valid ? coupon!.Code : null,
            course.Price,
            calc.DiscountAmount,
            calc.FinalPrice));
    }

    /// <inheritdoc />
    public async Task<Result<PagedList<CouponResponse>>> GetAllAsync(int page = 1, int pageSize = 12, CancellationToken ct = default)
    {
        var normalizedPage = Math.Max(1, page);
        var normalizedPageSize = Math.Clamp(pageSize, 1, 50);

        var query = unitOfWork.Repository<Coupon>()
            .Query()
            .OrderByDescending(c => c.Id);

        var totalCount = await query.CountAsync(ct);

        var items = await query
            .Skip((normalizedPage - 1) * normalizedPageSize)
            .Take(normalizedPageSize)
            .Select(c => new CouponResponse(
                c.Id,
                c.Code,
                c.DiscountType,
                c.Value,
                c.ExpiresAt,
                c.MaxUses,
                c.UsedCount,
                c.IsActive,
                c.CourseId))
            .ToListAsync(ct);

        return Result<PagedList<CouponResponse>>.Success(
            new PagedList<CouponResponse>(items, normalizedPage, normalizedPageSize, totalCount));
    }

    /// <inheritdoc />
    public async Task<Result<CouponResponse>> CreateAsync(CreateCouponRequest request, CancellationToken ct = default)
    {
        var normalizedCode = request.Code.Trim().ToUpperInvariant();
        var repo = unitOfWork.Repository<Coupon>();

        if (await repo.Query().AnyAsync(c => c.Code == normalizedCode, ct))
            return Result<CouponResponse>.Fail(Errors.Coupon.DuplicateCode);

        var coupon = new Coupon
        {
            Code = normalizedCode,
            DiscountType = request.DiscountType,
            Value = request.Value,
            ExpiresAt = request.ExpiresAt,
            MaxUses = request.MaxUses,
            UsedCount = 0,
            IsActive = true,
            CourseId = request.CourseId
        };

        await repo.AddAsync(coupon, ct);
        await unitOfWork.SaveChangesAsync(ct);

        return Result<CouponResponse>.Success(ToResponse(coupon));
    }

    /// <inheritdoc />
    public async Task<Result<CouponResponse>> UpdateAsync(int id, UpdateCouponRequest request, CancellationToken ct = default)
    {
        var repo = unitOfWork.Repository<Coupon>();
        var coupon = await repo.GetByIdAsync(id, ct);
        if (coupon is null)
            return Result<CouponResponse>.Fail(Errors.Coupon.NotFound);

        coupon.DiscountType = request.DiscountType;
        coupon.Value = request.Value;
        coupon.ExpiresAt = request.ExpiresAt;
        coupon.MaxUses = request.MaxUses;
        coupon.IsActive = request.IsActive;
        coupon.CourseId = request.CourseId;

        repo.Update(coupon);
        await unitOfWork.SaveChangesAsync(ct);

        return Result<CouponResponse>.Success(ToResponse(coupon));
    }

    /// <inheritdoc />
    public async Task<Result> DeleteAsync(int id, CancellationToken ct = default)
    {
        var repo = unitOfWork.Repository<Coupon>();
        var coupon = await repo.GetByIdAsync(id, ct);
        if (coupon is null)
            return Result.Fail(Errors.Coupon.NotFound);

        coupon.IsActive = false;
        repo.Update(coupon);
        await unitOfWork.SaveChangesAsync(ct);

        return Result.Success();
    }

    private static CouponResponse ToResponse(Coupon c) =>
        new(c.Id, c.Code, c.DiscountType, c.Value, c.ExpiresAt, c.MaxUses, c.UsedCount, c.IsActive, c.CourseId);
}
