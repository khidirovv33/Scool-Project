using FluentValidation;
using _3DEducation.Application.Oceans.Commands;

namespace _3DEducation.Application.Oceans.Validators;

public class CreateOceanCommandValidator : AbstractValidator<CreateOceanCommand>
{
    public CreateOceanCommandValidator()
    {
        RuleFor(o => o.Name).NotEmpty().MaximumLength(150);
        RuleFor(o => o.Area).GreaterThanOrEqualTo(0);
        RuleFor(o => o.Latitude).InclusiveBetween(-90, 90);
        RuleFor(o => o.Longitude).InclusiveBetween(-180, 180);
    }
}
