using FluentValidation;
using _3DEducation.Application.Lakes.Commands;

namespace _3DEducation.Application.Lakes.Validators;

public class UpdateLakeCommandValidator : AbstractValidator<UpdateLakeCommand>
{
    public UpdateLakeCommandValidator()
    {
        RuleFor(l => l.Name).NotEmpty().MaximumLength(150);
        RuleFor(l => l.Area).GreaterThanOrEqualTo(0);
        RuleFor(l => l.Depth).GreaterThanOrEqualTo(0);
        RuleFor(l => l.Latitude).InclusiveBetween(-90, 90);
        RuleFor(l => l.Longitude).InclusiveBetween(-180, 180);
    }
}
