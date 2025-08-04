using FluentValidation;

namespace WebApiMediaTRnet8.Application.Products.Validators
{
    // Application/Products/Validators/CreateProductValidator.cs
    public class CreateProductValidator : AbstractValidator<CreateProductDto>
    {
        public CreateProductValidator()
        {
            RuleFor(x => x.Name).NotEmpty().MinimumLength(3);
            RuleFor(x => x.Price).GreaterThan(0);
        }
    }

}
