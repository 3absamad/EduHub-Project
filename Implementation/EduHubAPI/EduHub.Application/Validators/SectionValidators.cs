using EduHub.Application.Dtos.SectionDtos;
using FluentValidation;

namespace EduHub.Application.Validators;

/// <summary>Validator for <see cref="CreateSectionRequest"/>.</summary>
public sealed class CreateSectionRequestValidator : AbstractValidator<CreateSectionRequest>
{
    /// <summary>Initializes validation rules for creating a section.</summary>
    public CreateSectionRequestValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Section title is required.")
            .MaximumLength(200).WithMessage("Section title must not exceed 200 characters.");

        RuleFor(x => x.OrderIndex)
            .GreaterThanOrEqualTo(0).WithMessage("OrderIndex cannot be negative.")
            .When(x => x.OrderIndex.HasValue);
    }
}

/// <summary>Validator for <see cref="UpdateSectionRequest"/>.</summary>
public sealed class UpdateSectionRequestValidator : AbstractValidator<UpdateSectionRequest>
{
    /// <summary>Initializes validation rules for updating a section.</summary>
    public UpdateSectionRequestValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Section title is required.")
            .MaximumLength(200).WithMessage("Section title must not exceed 200 characters.");

        RuleFor(x => x.OrderIndex)
            .GreaterThanOrEqualTo(0).WithMessage("OrderIndex cannot be negative.");
    }
}

/// <summary>Validator for <see cref="ReorderSectionsRequest"/>.</summary>
public sealed class ReorderSectionsRequestValidator : AbstractValidator<ReorderSectionsRequest>
{
    /// <summary>Initializes validation rules for reordering sections.</summary>
    public ReorderSectionsRequestValidator()
    {
        RuleFor(x => x.SectionIds)
            .NotEmpty().WithMessage("SectionIds must contain at least one section ID.")
            .Must(ids => ids is not null && ids.All(id => id > 0))
            .WithMessage("All section IDs must be positive integers.")
            .Must(ids => ids is not null && ids.Distinct().Count() == ids.Count)
            .WithMessage("SectionIds must not contain duplicates.");
    }
}
