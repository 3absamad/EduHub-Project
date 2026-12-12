using EduHub.Application.Common.DTOs.CategoryDtos;
using FluentValidation;

namespace EduHub.Application.Common.Validators
{
    /// <summary>Validator for <see cref="CreateCategoryDto"/>.</summary>
    public class CreateCategoryValidator : AbstractValidator<CreateCategoryDto>
    {
        /// <summary>Initializes validation rules for creating a category.</summary>
        public CreateCategoryValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty()
                .WithMessage("Category name is required.");
        }
    }

    /// <summary>Validator for <see cref="UpdateCategoryDto"/>.</summary>
    public class UpdateCategoryValidator : AbstractValidator<UpdateCategoryDto>
    {
        /// <summary>Initializes validation rules for updating a category.</summary>
        public UpdateCategoryValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty()
                .WithMessage("Category name is required.");
        }
    }

    /// <summary>Validator for <see cref="CreateSubCategoryDto"/>.</summary>
    public class CreateSubCategoryValidator : AbstractValidator<CreateSubCategoryDto>
    {
        /// <summary>Initializes validation rules for creating a subcategory.</summary>
        public CreateSubCategoryValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty()
                .WithMessage("Subcategory name is required.");
        }
    }
}
