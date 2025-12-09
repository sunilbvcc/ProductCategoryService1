using FluentValidation;
using ProductCategoryService.Application.Commands;

namespace ProductCategoryService.Application.Validators
{
    public class ProductValidator : AbstractValidator<CreateProductCommand>
    {

        public ProductValidator()
        {
            RuleFor(x => x.Name).NotEmpty().WithMessage("Name is required.");
            RuleFor(x => x.Price).GreaterThan(0).WithMessage("Price must be positive.");
            RuleFor(x => x.CategoryId).NotEmpty().WithMessage("CategoryId is required.");
        }
    }
}
