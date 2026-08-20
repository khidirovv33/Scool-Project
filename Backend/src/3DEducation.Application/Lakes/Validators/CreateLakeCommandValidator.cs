using FluentValidation;
using _3DEducation.Application.Lakes.Commands;

namespace _3DEducation.Application.Lakes.Validators;

public class CreateLakeCommandValidator : AbstractValidator<CreateLakeCommand>
{
    public CreateLakeCommandValidator()
    {
        RuleFor(l => l.Name).NotEmpty().MaximumLength(150);
        RuleFor(l => l.Area).GreaterThanOrEqualTo(0);
        RuleFor(l => l.Depth).GreaterThanOrEqualTo(0);
        RuleFor(l => l.Latitude).InclusiveBetween(-90, 90);
        RuleFor(l => l.Longitude).InclusiveBetween(-180, 180);
    }
}
