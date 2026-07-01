using BusinessLogicLayer.DTO;
using FluentValidation;

namespace BusinessLogicLayer.Validators;

public class UpdateProductRequestValidator :AbstractValidator<UpdateProductRequest>
{
    public UpdateProductRequestValidator()
    {
        //RuleFor(p => p.ID)
        // .NotEmpty().WithMessage("Product ID can't be blank");

        RuleFor(p => p.Name)
         .NotEmpty().WithMessage("Product Name can't be blank");

        RuleFor(p => p.Category)
          .IsInEnum().WithMessage("Category Name can't be blank");


        RuleFor(p => p.UnitPrice)
          .InclusiveBetween(0, double.MaxValue).WithMessage($"Unit Price should between 0 to {double.MaxValue}");


        RuleFor(p => p.QuantityInStock)
          .InclusiveBetween(0, int.MaxValue).WithMessage($"Quantity in Stock should between 0 to {int.MaxValue}");
    }
}
