using FluentValidation;
using Microsoft.EntityFrameworkCore;
using _3DEducation.Application.Common.Interfaces;
using _3DEducation.Application.Mountains.Commands;

namespace _3DEducation.Application.Mountains.Validators;

public class UpdateMountainCommandValidator : AbstractValidator<UpdateMountainCommand>
{
    private readonly IAppDbContext _context;

    public UpdateMountainCommandValidator(IAppDbContext context)
    {
        _context = context;

        RuleFor(m => m.Name).NotEmpty().MaximumLength(150);
        RuleFor(m => m.Height).GreaterThanOrEqualTo(0);
        RuleFor(m => m.Latitude).InclusiveBetween(-90, 90);
        RuleFor(m => m.Longitude).InclusiveBetween(-180, 180);
        RuleFor(m => m.CountryId).MustAsync(CountryExists).WithMessage("Country does not exist");
    }

    private async Task<bool> CountryExists(int countryId, CancellationToken cancellationToken)
    {
        return await _context.Countries.AnyAsync(c => c.Id == countryId, cancellationToken);
    }
}
