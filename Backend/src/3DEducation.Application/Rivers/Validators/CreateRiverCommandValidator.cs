using FluentValidation;
using _3DEducation.Application.Rivers.Commands;

namespace _3DEducation.Application.Rivers.Validators;

public class CreateRiverCommandValidator : AbstractValidator<CreateRiverCommand>
{
    public CreateRiverCommandValidator()
    {
        RuleFor(r => r.Name).NotEmpty().MaximumLength(150);
        RuleFor(r => r.Length).GreaterThanOrEqualTo(0);
        RuleFor(r => r.Latitude).InclusiveBetween(-90, 90);
        RuleFor(r => r.Longitude).InclusiveBetween(-180, 180);
    }
}
