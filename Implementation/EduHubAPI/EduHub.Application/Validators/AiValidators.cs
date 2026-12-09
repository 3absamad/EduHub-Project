using EduHub.Application.Dtos.AiDtos;
using FluentValidation;

namespace EduHub.Application.Validators;

/// <summary>Validator for <see cref="AskRequest"/>.</summary>
public sealed class AskRequestValidator : AbstractValidator<AskRequest>
{
    /// <summary>Initializes validation rules for AI questions.</summary>
    public AskRequestValidator() =>
        RuleFor(x => x.Question).NotEmpty().WithMessage("Question is required.")
            .MaximumLength(1000).WithMessage("Question must not exceed 1000 characters.");
}

/// <summary>Validator for <see cref="SupportDocumentRequest"/>.</summary>
public sealed class SupportDocumentRequestValidator : AbstractValidator<SupportDocumentRequest>
{
    /// <summary>Initializes validation rules for support documents.</summary>
    public SupportDocumentRequestValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Content).NotEmpty().MaximumLength(8000);
    }
}
