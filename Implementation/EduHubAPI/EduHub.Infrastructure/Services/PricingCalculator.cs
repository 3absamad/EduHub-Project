using EduHub.Domain.Entities.Transactions;
using EduHub.Domain.Enums;

namespace EduHub.Infrastructure.Services;

/// <summary>Result of validating a coupon and computing discounted pricing.</summary>
/// <param name="Valid">Whether the coupon was valid.</param>
/// <param name="Reason">The validation failure reason, if invalid.</param>
/// <param name="DiscountAmount">The calculated discount amount.</param>
/// <param name="FinalPrice">The resulting price.</param>
public sealed record PriceCalculationResult(
    bool Valid,
    string? Reason,
    decimal DiscountAmount,
    decimal FinalPrice);

/// <summary>Pure pricing and coupon discount calculator.</summary>
public static class PricingCalculator
{
    /// <summary>Validates a coupon against a course and computes the discount and final price.</summary>
    /// <param name="originalPrice">The original course price.</param>
    /// <param name="coupon">The coupon to validate.</param>
    /// <param name="courseId">The course identifier.</param>
    /// <param name="utcNow">The current UTC time used for expiration checks.</param>
    /// <returns>The validation and pricing result.</returns>
    public static PriceCalculationResult Calculate(decimal originalPrice, Coupon? coupon, int courseId, DateTime utcNow)
    {
        if (originalPrice < 0)
            originalPrice = 0;

        if (coupon is null)
            return new(false, "Coupon code not found.", 0m, originalPrice);

        if (!coupon.IsActive)
            return new(false, "Coupon is inactive.", 0m, originalPrice);

        if (coupon.ExpiresAt.HasValue && coupon.ExpiresAt.Value <= utcNow)
            return new(false, "Coupon has expired.", 0m, originalPrice);

        if (coupon.MaxUses.HasValue && coupon.UsedCount >= coupon.MaxUses.Value)
            return new(false, "Coupon usage limit has been reached.", 0m, originalPrice);

        if (coupon.CourseId.HasValue && coupon.CourseId.Value != courseId)
            return new(false, "Coupon is not valid for this course.", 0m, originalPrice);

        var rawDiscount = coupon.DiscountType switch
        {
            DiscountType.Percentage => Math.Round(originalPrice * (coupon.Value / 100m), 2, MidpointRounding.AwayFromZero),
            DiscountType.FixedAmount => coupon.Value,
            _ => 0m
        };

        var discountAmount = Math.Clamp(rawDiscount, 0m, originalPrice);
        var finalPrice = Math.Max(0m, originalPrice - discountAmount);

        return new(true, null, discountAmount, finalPrice);
    }
}
