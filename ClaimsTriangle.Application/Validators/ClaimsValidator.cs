using ClaimsTriangle.Domain.Models;
using FluentValidation;

namespace ClaimsTriangle.Application.Validators
{
    public class ClaimsValidator : AbstractValidator<Claims>
    {
        public ClaimsValidator()
        {
            RuleFor(x => x.Product).NotNull().NotEmpty().WithMessage("Product name should not be empty");

            RuleFor(x => x.DevelopmentYear).GreaterThanOrEqualTo(1800);

            RuleFor(x => x.OriginYear).GreaterThanOrEqualTo(1800);

            RuleFor(x => x.IncrementalValue).GreaterThanOrEqualTo(0);
        }
    }
}
