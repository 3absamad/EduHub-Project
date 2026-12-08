using EduHub.Application.Dtos.PaymentDtos;
using FluentValidation;

namespace EduHub.Application.Validators;

/// <summary>Validator for <see cref="CheckoutRequest"/>.</summary>
public sealed class CheckoutRequestValidator : AbstractValidator<CheckoutRequest>
{
    /// <summary>Initializes validation rules for checkout requests.</summary>
    public CheckoutRequestValidator()
    {
        RuleFor(x => x.CouponCode)
            .MaximumLength(50).WithMessage("Coupon code must not exceed 50 characters.")
            .When(x => !string.IsNullOrWhiteSpace(x.CouponCode));
    }
}
