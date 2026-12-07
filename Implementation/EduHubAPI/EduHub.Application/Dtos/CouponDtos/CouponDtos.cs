namespace EduHub.Application.Dtos.CouponDtos;

/// <summary>Request payload for validating a coupon against a specific course.</summary>
public sealed record ValidateCouponRequest(string Code, int CourseId);

/// <summary>Result of validating a coupon against a course price.</summary>
public sealed record CouponValidationResponse(
    bool Valid,
    string? Reason,
    int? CouponId,
    string? Code,
    decimal OriginalPrice,
    decimal DiscountAmount,
    decimal FinalPrice);

/// <summary>Admin request payload for creating a discount coupon.</summary>
public sealed record CreateCouponRequest(
    string Code,
    DiscountType DiscountType,
    decimal Value,
    DateTime? ExpiresAt,
    int? MaxUses,
    int? CourseId);

/// <summary>Admin request payload for updating a discount coupon.</summary>
public sealed record UpdateCouponRequest(
    DiscountType DiscountType,
    decimal Value,
    DateTime? ExpiresAt,
    int? MaxUses,
    bool IsActive,
    int? CourseId);

/// <summary>Coupon details returned to administrators.</summary>
public sealed record CouponResponse(
    int Id,
    string Code,
    DiscountType DiscountType,
    decimal Value,
    DateTime? ExpiresAt,
    int? MaxUses,
    int UsedCount,
    bool IsActive,
    int? CourseId);
