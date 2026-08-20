using FluentValidation;
using Microsoft.EntityFrameworkCore;
using _3DEducation.Application.Cities.Commands;
using _3DEducation.Application.Common.Interfaces;

namespace _3DEducation.Application.Cities.Validators;

public class UpdateCityCommandValidator : AbstractValidator<UpdateCityCommand>
{
    private readonly IAppDbContext _context;

    public UpdateCityCommandValidator(IAppDbContext context)
    {
        _context = context;

        RuleFor(c => c.Name).NotEmpty().MaximumLength(150);
        RuleFor(c => c.Population).GreaterThanOrEqualTo(0);
        RuleFor(c => c.Latitude).InclusiveBetween(-90, 90);
        RuleFor(c => c.Longitude).InclusiveBetween(-180, 180);
        RuleFor(c => c.CountryId)
            .MustAsync(CountryExists).WithMessage("Country does not exist");
    }

    private async Task<bool> CountryExists(int countryId, CancellationToken cancellationToken)
    {
        return await _context.Countries.AnyAsync(c => c.Id == countryId, cancellationToken);
    }
}
