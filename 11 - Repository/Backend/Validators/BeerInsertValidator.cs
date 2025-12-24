using Backend.DTOs;
using FluentValidation;

namespace Backend.Validators
{
    // Create dependency injection in Program.cs
    public class BeerInsertValidator : AbstractValidator<BeerInsertDto> // Ctrl + .
    {
        public BeerInsertValidator() {
            // RuleFor(x => x.Name).NotEmpty();
            RuleFor(x => x.Name).NotEmpty().WithMessage("Name is required");
            RuleFor(x => x.Name).Length(2, 20).WithMessage("The length of the name must be between 2 and 20 characters");
            RuleFor(x => x.BrandId).NotNull().WithMessage("Brand is required");
            RuleFor(x => x.BrandId).GreaterThan(0).WithMessage("Error with the value sent for the brand");
            RuleFor(x => x.Alcohol).GreaterThan(0).WithMessage("The {PropertyName} must be greater than 0");
        }
    }
}
