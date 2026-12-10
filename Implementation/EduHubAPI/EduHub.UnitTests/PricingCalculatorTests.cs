using EduHub.Domain.Entities.Transactions;
using EduHub.Domain.Enums;
using EduHub.Infrastructure.Services;
using FluentAssertions;

namespace EduHub.UnitTests;

/// <summary>
/// Unit tests for coupon discount and final price calculation logic.
/// </summary>
public sealed class PricingCalculatorTests
{
    private static readonly DateTime Now = new(2026, 12, 7, 12, 0, 0, DateTimeKind.Utc);

    /// <summary>
    /// Verifies that percentage coupons compute the expected discount amount and final price.
    /// </summary>
    [Fact]
    public void Calculate_PercentageDiscount_ComputesExpectedDiscountAndFinalPrice()
    {
        var coupon = new Coupon { Code = "SAVE20", DiscountType = DiscountType.Percentage, Value = 20m, IsActive = true };

        var result = PricingCalculator.Calculate(250m, coupon, courseId: 1, Now);

        result.Valid.Should().BeTrue();
        result.DiscountAmount.Should().Be(50m);
        result.FinalPrice.Should().Be(200m);
    }

    /// <summary>
    /// Verifies that fixed-amount discounts exceeding the course price clamp the final price to zero.
    /// </summary>
    [Fact]
    public void Calculate_FixedAmountExceedingPrice_ClampsFinalPriceToZero()
    {
        var coupon = new Coupon { Code = "BIG100", DiscountType = DiscountType.FixedAmount, Value = 100m, IsActive = true };

        var result = PricingCalculator.Calculate(60m, coupon, courseId: 1, Now);

        result.Valid.Should().BeTrue();
        result.DiscountAmount.Should().Be(60m);
        result.FinalPrice.Should().Be(0m);
    }

    /// <summary>
    /// Verifies that expired coupons are rejected as invalid.
    /// </summary>
    [Fact]
    public void Calculate_ExpiredCoupon_ReturnsInvalid()
    {
        var coupon = new Coupon
        {
            Code = "OLD",
            DiscountType = DiscountType.Percentage,
            Value = 10m,
            IsActive = true,
            ExpiresAt = Now.AddMinutes(-1)
        };

        var result = PricingCalculator.Calculate(100m, coupon, courseId: 1, Now);

        result.Valid.Should().BeFalse();
        result.DiscountAmount.Should().Be(0m);
        result.FinalPrice.Should().Be(100m);
    }

    /// <summary>
    /// Verifies that coupons that have reached their maximum usage count are rejected as invalid.
    /// </summary>
    [Fact]
    public void Calculate_MaxUsesReached_ReturnsInvalid()
    {
        var coupon = new Coupon
        {
            Code = "MAXED",
            DiscountType = DiscountType.FixedAmount,
            Value = 25m,
            IsActive = true,
            MaxUses = 5,
            UsedCount = 5
        };

        var result = PricingCalculator.Calculate(100m, coupon, courseId: 1, Now);

        result.Valid.Should().BeFalse();
    }

    /// <summary>
    /// Verifies that course-scoped coupons are rejected when applied to a different course.
    /// </summary>
    [Fact]
    public void Calculate_WrongCourse_ReturnsInvalid()
    {
        var coupon = new Coupon
        {
            Code = "COURSE2",
            DiscountType = DiscountType.Percentage,
            Value = 15m,
            IsActive = true,
            CourseId = 2
        };

        var result = PricingCalculator.Calculate(100m, coupon, courseId: 1, Now);

        result.Valid.Should().BeFalse();
    }
}
