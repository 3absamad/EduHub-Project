using EduHub.Application.Dtos.CouponDtos;

namespace EduHub.Application.Services;

/// <summary>Manages discount coupon validation and administration.</summary>
public interface ICouponService
{
    /// <summary>Validates a coupon code against a specific course.</summary>
    Task<Result<CouponValidationResponse>> ValidateAsync(ValidateCouponRequest request, CancellationToken ct = default);

    /// <summary>Retrieves a paginated list of all coupons for administration.</summary>
    Task<Result<PagedList<CouponResponse>>> GetAllAsync(int page = 1, int pageSize = 12, CancellationToken ct = default);

    /// <summary>Creates a new coupon.</summary>
    Task<Result<CouponResponse>> CreateAsync(CreateCouponRequest request, CancellationToken ct = default);

    /// <summary>Updates an existing coupon.</summary>
    Task<Result<CouponResponse>> UpdateAsync(int id, UpdateCouponRequest request, CancellationToken ct = default);

    /// <summary>Soft-deletes a coupon by setting IsActive = false.</summary>
    Task<Result> DeleteAsync(int id, CancellationToken ct = default);
}
