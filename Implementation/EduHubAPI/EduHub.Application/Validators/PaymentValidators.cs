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

        RuleFor(x => x.SuccessUrl)
            .MaximumLength(2048)
            .When(x => !string.IsNullOrWhiteSpace(x.SuccessUrl));

        RuleFor(x => x.CancelUrl)
            .MaximumLength(2048)
            .When(x => !string.IsNullOrWhiteSpace(x.CancelUrl));
    }
}

/// <summary>Validator for <see cref="ConfirmCheckoutRequest"/>.</summary>
public sealed class ConfirmCheckoutRequestValidator : AbstractValidator<ConfirmCheckoutRequest>
{
    /// <summary>Initializes validation rules for checkout confirmation requests.</summary>
    public ConfirmCheckoutRequestValidator()
    {
        RuleFor(x => x.SessionId)
            .NotEmpty().WithMessage("Stripe session ID is required.")
            .MaximumLength(255);
    }
}
