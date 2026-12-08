using EduHub.Application.Dtos.AdminDtos;
using FluentValidation;

namespace EduHub.Application.Validators;

public class UpdateUserStatusDtoValidator : AbstractValidator<UpdateUserStatusDto>
{
    // No required fields beyond the boolean itself; reserved for future rules
    // (e.g. a required reason) without breaking the registered validator pattern.
}

public class UpdateSettingDtoValidator : AbstractValidator<UpdateSettingDto>
{
    public UpdateSettingDtoValidator()
    {
        RuleFor(x => x.Value)
            .NotEmpty().WithMessage("Value is required.")
            .Must(v => double.TryParse(v, out var n) && n > 0)
            .WithMessage("Value must be a number greater than 0.");
    }
}