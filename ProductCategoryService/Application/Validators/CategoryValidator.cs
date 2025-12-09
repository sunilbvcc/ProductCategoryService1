using FluentValidation;
using ProductCategoryService.Application.Commands;

namespace ProductCategoryService.Application.Validators
{
    public class CategoryValidator : AbstractValidator<CreateCategoryCommand>
    {
        public CategoryValidator()
        {
            RuleFor(x => x.Name).NotEmpty().WithMessage("Name is required.");
           //// RuleFor(x => x.Description).NotEmpty().WithMessage("Desc must be positive.");
            RuleFor(x => x.CategoryId).NotEmpty().WithMessage("CategoryId is required.");
        }
    }
}
