using FluentValidation;
using _3DEducation.Application.Seas.Commands;

namespace _3DEducation.Application.Seas.Validators;

public class CreateSeaCommandValidator : AbstractValidator<CreateSeaCommand>
{
    public CreateSeaCommandValidator()
    {
        RuleFor(s => s.Name).NotEmpty().MaximumLength(150);
        RuleFor(s => s.Area).GreaterThanOrEqualTo(0);
        RuleFor(s => s.Latitude).InclusiveBetween(-90, 90);
        RuleFor(s => s.Longitude).InclusiveBetween(-180, 180);
    }
}
