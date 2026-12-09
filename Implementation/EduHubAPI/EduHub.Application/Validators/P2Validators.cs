using EduHub.Application.Dtos.P2Dtos;
using FluentValidation;
namespace EduHub.Application.Validators;
/// <summary>
/// Validates rating values and review comment length.
/// </summary>
public sealed class ReviewRequestValidator : AbstractValidator<ReviewRequest>
{
    /// <summary>Initializes validation rules for reviews.</summary>
    public ReviewRequestValidator(){RuleFor(x=>x.RatingValue).InclusiveBetween(1,5);RuleFor(x=>x.Comment).NotEmpty().MaximumLength(1000);}
}
/// <summary>
/// Validates announcement titles and message content.
/// </summary>
public sealed class AnnouncementRequestValidator : AbstractValidator<AnnouncementRequest>
{
    /// <summary>Initializes validation rules for announcements.</summary>
    public AnnouncementRequestValidator(){RuleFor(x=>x.Title).NotEmpty().MaximumLength(200);RuleFor(x=>x.Message).NotEmpty().MaximumLength(4000);}
}
/// <summary>
/// Validates editable profile fields.
/// </summary>
public sealed class UpdateProfileRequestValidator : AbstractValidator<UpdateProfileRequest>
{
    /// <summary>Initializes validation rules for profile updates.</summary>
    public UpdateProfileRequestValidator(){RuleFor(x=>x.FirstName).NotEmpty().MaximumLength(100);RuleFor(x=>x.LastName).NotEmpty().MaximumLength(100);RuleFor(x=>x.Bio).MaximumLength(2000);RuleFor(x=>x.ProfilePictureUrl).MaximumLength(1000);RuleFor(x=>x.EducationLevel).MaximumLength(100);RuleFor(x=>x.Qualifications).MaximumLength(2000);}
}
/// <summary>
/// Validates password change input.
/// </summary>
public sealed class ChangePasswordRequestValidator : AbstractValidator<ChangePasswordRequest>
{
    /// <summary>Initializes validation rules for password changes.</summary>
    public ChangePasswordRequestValidator(){RuleFor(x=>x.CurrentPassword).NotEmpty();RuleFor(x=>x.NewPassword).NotEmpty().MinimumLength(8);}
}
