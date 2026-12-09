using EduHub.Application.Dtos.LessonDtos;
using FluentValidation;

namespace EduHub.Application.Validators;

/// <summary>Provides shared validation rules for lesson requests.</summary>
internal static class LessonValidationRules
{
    /// <summary>Applies common lesson field rules to a lesson validator.</summary>
    /// <typeparam name="T">The request type being validated.</typeparam>
    /// <param name="validator">The validator receiving the rules.</param>
    /// <param name="title">Gets the lesson title from the request.</param>
    /// <param name="contentType">Gets the content type from the request.</param>
    /// <param name="durationInMinutes">Gets the lesson duration from the request.</param>
    public static void ApplyCommonRules<T>(
        AbstractValidator<T> validator,
        Func<T, string> title,
        Func<T, string> contentType,
        Func<T, int> durationInMinutes)
    {
        validator.RuleFor(x => title(x))
            .NotEmpty().WithMessage("Lesson title is required.")
            .MaximumLength(200).WithMessage("Lesson title must not exceed 200 characters.")
            .OverridePropertyName("Title");

        validator.RuleFor(x => contentType(x))
            .NotEmpty().WithMessage("ContentType is required.")
            .MaximumLength(50).WithMessage("ContentType must not exceed 50 characters.")
            .OverridePropertyName("ContentType");

        validator.RuleFor(x => durationInMinutes(x))
            .GreaterThanOrEqualTo(0).WithMessage("DurationInMinutes cannot be negative.")
            .OverridePropertyName("DurationInMinutes");
    }
}

/// <summary>Validator for <see cref="CreateLessonRequest"/>.</summary>
public sealed class CreateLessonRequestValidator : AbstractValidator<CreateLessonRequest>
{
    /// <summary>Initializes validation rules for creating a lesson.</summary>
    public CreateLessonRequestValidator()
    {
        LessonValidationRules.ApplyCommonRules(
            this,
            x => x.Title,
            x => x.ContentType,
            x => x.DurationInMinutes);

        RuleFor(x => x.OrderIndex)
            .GreaterThanOrEqualTo(0).WithMessage("OrderIndex cannot be negative.")
            .When(x => x.OrderIndex.HasValue);
    }
}

/// <summary>Validator for <see cref="UpdateLessonRequest"/>.</summary>
public sealed class UpdateLessonRequestValidator : AbstractValidator<UpdateLessonRequest>
{
    /// <summary>Initializes validation rules for updating a lesson.</summary>
    public UpdateLessonRequestValidator()
    {
        LessonValidationRules.ApplyCommonRules(
            this,
            x => x.Title,
            x => x.ContentType,
            x => x.DurationInMinutes);

        RuleFor(x => x.OrderIndex)
            .GreaterThanOrEqualTo(0).WithMessage("OrderIndex cannot be negative.");
    }
}

/// <summary>Validator for <see cref="ReorderLessonsRequest"/>.</summary>
public sealed class ReorderLessonsRequestValidator : AbstractValidator<ReorderLessonsRequest>
{
    /// <summary>Initializes validation rules for reordering lessons.</summary>
    public ReorderLessonsRequestValidator()
    {
        RuleFor(x => x.LessonIds)
            .NotEmpty().WithMessage("LessonIds must contain at least one lesson ID.")
            .Must(ids => ids is not null && ids.All(id => id > 0))
            .WithMessage("All lesson IDs must be positive integers.")
            .Must(ids => ids is not null && ids.Distinct().Count() == ids.Count)
            .WithMessage("LessonIds must not contain duplicates.");
    }
}
