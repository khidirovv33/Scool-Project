using FluentValidation;
using Microsoft.EntityFrameworkCore;
using _3DEducation.Application.Common.Interfaces;
using _3DEducation.Application.Countries.Commands;

namespace _3DEducation.Application.Countries.Validators;

public class CreateCountryCommandValidator : AbstractValidator<CreateCountryCommand>
{
    private readonly IAppDbContext _context;

    public CreateCountryCommandValidator(IAppDbContext context)
    {
        _context = context;

        RuleFor(c => c.Name).NotEmpty().MaximumLength(150);
        RuleFor(c => c.Code).NotEmpty().MaximumLength(10)
            .MustAsync(BeUniqueCode).WithMessage("Country code must be unique");
        RuleFor(c => c.Capital).NotEmpty().MaximumLength(150);
        RuleFor(c => c.Area).GreaterThanOrEqualTo(0);
        RuleFor(c => c.Population).GreaterThanOrEqualTo(0);
        RuleFor(c => c.Latitude).InclusiveBetween(-90, 90);
        RuleFor(c => c.Longitude).InclusiveBetween(-180, 180);
        RuleFor(c => c.ContinentId)
            .MustAsync(ContinentExists).WithMessage("Continent does not exist");
    }

    private async Task<bool> BeUniqueCode(string code, CancellationToken cancellationToken)
    {
        return !await _context.Countries.AnyAsync(c => c.Code == code, cancellationToken);
    }

    private async Task<bool> ContinentExists(int continentId, CancellationToken cancellationToken)
    {
        return await _context.Continents.AnyAsync(c => c.Id == continentId, cancellationToken);
    }
}
