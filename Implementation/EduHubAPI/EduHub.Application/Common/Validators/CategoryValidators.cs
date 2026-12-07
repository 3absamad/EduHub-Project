using EduHub.Application.Common.DTOs.CategoryDtos;
using FluentValidation;

namespace EduHub.Application.Common.Validators
{
    public class CreateCategoryValidator : AbstractValidator<CreateCategoryDto>
    {
        public CreateCategoryValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty()
                .WithMessage("Category name is required.");
        }
    }

    public class UpdateCategoryValidator : AbstractValidator<UpdateCategoryDto>
    {
        public UpdateCategoryValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty()
                .WithMessage("Category name is required.");
        }
    }

    public class CreateSubCategoryValidator : AbstractValidator<CreateSubCategoryDto>
    {
        public CreateSubCategoryValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty()
                .WithMessage("Subcategory name is required.");
        }
    }
}
