using EduHub.Application.Dtos.CourseDtos;
using FluentValidation;

namespace EduHub.Application.Validators;

/// <summary>Provides shared validation rules for course requests.</summary>
internal static class CourseValidationRules
{
    /// <summary>Applies common course field rules to a course validator.</summary>
    /// <typeparam name="T">The request type being validated.</typeparam>
    /// <param name="validator">The validator receiving the rules.</param>
    /// <param name="title">Gets the course title from the request.</param>
    /// <param name="description">Gets the course description from the request.</param>
    /// <param name="price">Gets the course price from the request.</param>
    /// <param name="level">Gets the course level from the request.</param>
    /// <param name="subCategoryId">Gets the subcategory identifier from the request.</param>
    /// <param name="thumbnailUrl">Gets the optional thumbnail URL from the request.</param>
    public static void ApplyCommonRules<T>(
        AbstractValidator<T> validator,
        Func<T, string> title,
        Func<T, string> description,
        Func<T, decimal> price,
        Func<T, CourseLevel> level,
        Func<T, int> subCategoryId,
        Func<T, string?> thumbnailUrl)
    {
        validator.RuleFor(x => title(x))
            .NotEmpty().WithMessage("Course title is required.")
            .MaximumLength(200).WithMessage("Course title must not exceed 200 characters.")
            .OverridePropertyName("Title");

        validator.RuleFor(x => description(x))
            .NotEmpty().WithMessage("Course description is required.")
            .MaximumLength(4000).WithMessage("Course description must not exceed 4000 characters.")
            .OverridePropertyName("Description");

        validator.RuleFor(x => price(x))
            .GreaterThanOrEqualTo(0).WithMessage("Price cannot be negative.")
            .OverridePropertyName("Price");

        validator.RuleFor(x => level(x))
            .IsInEnum().WithMessage("Invalid course level.")
            .OverridePropertyName("Level");

        validator.RuleFor(x => subCategoryId(x))
            .GreaterThan(0).WithMessage("A valid SubCategoryId is required.")
            .OverridePropertyName("SubCategoryId");

        validator.RuleFor(x => thumbnailUrl(x))
            .MaximumLength(1000).WithMessage("ThumbnailUrl must not exceed 1000 characters.")
            .Must(BeAValidHttpUrl).WithMessage("ThumbnailUrl must be a valid HTTP or HTTPS URL.")
            .When(x => !string.IsNullOrWhiteSpace(thumbnailUrl(x)))
            .OverridePropertyName("ThumbnailUrl");
    }

    private static bool BeAValidHttpUrl(string? url) =>
        Uri.TryCreate(url, UriKind.Absolute, out var uri)
        && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps);
}

/// <summary>Validator for <see cref="CreateCourseRequest"/>.</summary>
public sealed class CreateCourseRequestValidator : AbstractValidator<CreateCourseRequest>
{
    /// <summary>Initializes validation rules for creating a course.</summary>
    public CreateCourseRequestValidator()
    {
        CourseValidationRules.ApplyCommonRules(
            this,
            x => x.Title,
            x => x.Description,
            x => x.Price,
            x => x.Level,
            x => x.SubCategoryId,
            x => x.ThumbnailUrl);
    }
}

/// <summary>Validator for <see cref="UpdateCourseRequest"/>.</summary>
public sealed class UpdateCourseRequestValidator : AbstractValidator<UpdateCourseRequest>
{
    /// <summary>Initializes validation rules for updating a course.</summary>
    public UpdateCourseRequestValidator()
    {
        CourseValidationRules.ApplyCommonRules(
            this,
            x => x.Title,
            x => x.Description,
            x => x.Price,
            x => x.Level,
            x => x.SubCategoryId,
            x => x.ThumbnailUrl);
    }
}

/// <summary>Validator for <see cref="CourseFilterRequest"/>.</summary>
public sealed class CourseFilterRequestValidator : AbstractValidator<CourseFilterRequest>
{
    /// <summary>Initializes validation rules for course search and filtering.</summary>
    public CourseFilterRequestValidator()
    {
        RuleFor(x => x.Page)
            .GreaterThanOrEqualTo(1).WithMessage("Page must be at least 1.");

        RuleFor(x => x.PageSize)
            .InclusiveBetween(1, 50).WithMessage("PageSize must be between 1 and 50.");

        RuleFor(x => x.MinPrice)
            .GreaterThanOrEqualTo(0).WithMessage("MinPrice cannot be negative.")
            .When(x => x.MinPrice.HasValue);

        RuleFor(x => x.MaxPrice)
            .GreaterThanOrEqualTo(0).WithMessage("MaxPrice cannot be negative.")
            .When(x => x.MaxPrice.HasValue);

        RuleFor(x => x)
            .Must(x => !x.MinPrice.HasValue || !x.MaxPrice.HasValue || x.MaxPrice >= x.MinPrice)
            .WithMessage("MaxPrice must be greater than or equal to MinPrice.")
            .OverridePropertyName("MaxPrice");

        RuleFor(x => x.MinRating)
            .InclusiveBetween(0, 5).WithMessage("MinRating must be between 0 and 5.")
            .When(x => x.MinRating.HasValue);
    }
}

/// <summary>Validator for <see cref="RejectCourseRequest"/>.</summary>
public sealed class RejectCourseRequestValidator : AbstractValidator<RejectCourseRequest>
{
    /// <summary>Initializes validation rules for rejecting a course.</summary>
    public RejectCourseRequestValidator()
    {
        RuleFor(x => x.Reason)
            .NotEmpty().WithMessage("A rejection reason is required.")
            .MaximumLength(1000).WithMessage("Rejection reason must not exceed 1000 characters.");
    }
}
