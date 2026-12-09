using EduHub.Application.Dtos.CouponDtos;
using FluentValidation;

namespace EduHub.Application.Validators;

/// <summary>Provides shared validation rules for coupon values.</summary>
internal static class CouponValidationRules
{
    /// <summary>Applies discount value and usage-limit rules to a coupon validator.</summary>
    /// <typeparam name="T">The request type being validated.</typeparam>
    /// <param name="validator">The validator receiving the rules.</param>
    /// <param name="discountType">Gets the discount type from the request.</param>
    /// <param name="value">Gets the discount value from the request.</param>
    /// <param name="maxUses">Gets the optional usage limit from the request.</param>
    public static void ApplyValueRules<T>(
        AbstractValidator<T> validator,
        Func<T, DiscountType> discountType,
        Func<T, decimal> value,
        Func<T, int?> maxUses)
    {
        validator.RuleFor(x => discountType(x))
            .IsInEnum().WithMessage("Invalid discount type.")
            .OverridePropertyName("DiscountType");

        validator.RuleFor(x => value(x))
            .InclusiveBetween(1m, 100m).WithMessage("Percentage discount value must be between 1 and 100.")
            .When(x => discountType(x) == DiscountType.Percentage)
            .OverridePropertyName("Value");

        validator.RuleFor(x => value(x))
            .GreaterThan(0m).WithMessage("Fixed discount amount must be greater than 0.")
            .When(x => discountType(x) == DiscountType.FixedAmount)
            .OverridePropertyName("Value");

        validator.RuleFor(x => maxUses(x))
            .GreaterThan(0).WithMessage("MaxUses must be greater than 0.")
            .When(x => maxUses(x).HasValue)
            .OverridePropertyName("MaxUses");
    }
}

/// <summary>Validator for <see cref="ValidateCouponRequest"/>.</summary>
public sealed class ValidateCouponRequestValidator : AbstractValidator<ValidateCouponRequest>
{
    /// <summary>Initializes validation rules for validating a coupon.</summary>
    public ValidateCouponRequestValidator()
    {
        RuleFor(x => x.Code)
            .NotEmpty().WithMessage("Coupon code is required.")
            .MaximumLength(50).WithMessage("Coupon code must not exceed 50 characters.");

        RuleFor(x => x.CourseId)
            .GreaterThan(0).WithMessage("A valid CourseId is required.");
    }
}

/// <summary>Validator for <see cref="CreateCouponRequest"/>.</summary>
public sealed class CreateCouponRequestValidator : AbstractValidator<CreateCouponRequest>
{
    /// <summary>Initializes validation rules for creating a coupon.</summary>
    public CreateCouponRequestValidator()
    {
        RuleFor(x => x.Code)
            .NotEmpty().WithMessage("Coupon code is required.")
            .MaximumLength(50).WithMessage("Coupon code must not exceed 50 characters.");

        CouponValidationRules.ApplyValueRules(this, x => x.DiscountType, x => x.Value, x => x.MaxUses);
    }
}

/// <summary>Validator for <see cref="UpdateCouponRequest"/>.</summary>
public sealed class UpdateCouponRequestValidator : AbstractValidator<UpdateCouponRequest>
{
    /// <summary>Initializes validation rules for updating a coupon.</summary>
    public UpdateCouponRequestValidator()
    {
        CouponValidationRules.ApplyValueRules(this, x => x.DiscountType, x => x.Value, x => x.MaxUses);
    }
}
