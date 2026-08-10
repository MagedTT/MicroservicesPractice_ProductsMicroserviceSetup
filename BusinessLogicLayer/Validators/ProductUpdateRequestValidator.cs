using BusinessLogicLayer.DTOs;
using FluentValidation;

namespace BusinessLogicLayer.Validators;

public class ProductUpdateRequestValidator : AbstractValidator<ProductUpdateRequest>
{
    public ProductUpdateRequestValidator()
    {
        RuleFor(x => x.ProductID)
            .NotEmpty()
            .WithMessage("{PropertyName} is Required.");

        RuleFor(x => x.ProductName)
            .NotEmpty()
            .WithMessage("{PropertyName} is Required.");

        RuleFor(x => x.Category)
            .IsInEnum()
            .WithMessage("{PropertyName} is Required.");

        RuleFor(x => x.UnitPrice)
            .InclusiveBetween(0, double.MaxValue)
            .WithMessage("{PropertyName} should be between the required range.");

        RuleFor(x => x.QuantityInStock)
            .InclusiveBetween(0, int.MaxValue)
            .WithMessage($"Quantity in Stock should be between 0 to {int.MaxValue}.");
    }
}