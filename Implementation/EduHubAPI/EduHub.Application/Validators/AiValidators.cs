using EduHub.Application.Dtos.AiDtos;
using FluentValidation;

namespace EduHub.Application.Validators;

public sealed class AskRequestValidator : AbstractValidator<AskRequest>
{
    public AskRequestValidator() =>
        RuleFor(x => x.Question).NotEmpty().WithMessage("Question is required.")
            .MaximumLength(1000).WithMessage("Question must not exceed 1000 characters.");
}

public sealed class SupportDocumentRequestValidator : AbstractValidator<SupportDocumentRequest>
{
    public SupportDocumentRequestValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Content).NotEmpty().MaximumLength(8000);
    }
}