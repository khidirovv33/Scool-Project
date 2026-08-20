using FluentValidation;
using Microsoft.EntityFrameworkCore;
using _3DEducation.Application.Common.Interfaces;
using _3DEducation.Application.Countries.DTOs;
using ValidationException = _3DEducation.Application.Common.Exceptions.ValidationException;

namespace _3DEducation.Application.Countries.Commands;

public record UpdateCountryCommand(
    int Id,
    string Name,
    string Code,
    string Capital,
    decimal Area,
    long Population,
    string? Description,
    double Latitude,
    double Longitude,
    int ContinentId);

public class UpdateCountryCommandHandler
{
    private readonly IAppDbContext _context;
    private readonly IValidator<UpdateCountryCommand> _validator;

    public UpdateCountryCommandHandler(IAppDbContext context, IValidator<UpdateCountryCommand> validator)
    {
        _context = context;
        _validator = validator;
    }

    public async Task<CountryDto?> Handle(UpdateCountryCommand command, CancellationToken cancellationToken = default)
    {
        var validationResult = await _validator.ValidateAsync(command, cancellationToken);
        if (!validationResult.IsValid)
        {
            throw new ValidationException(validationResult.Errors);
        }

        var country = await _context.Countries.FirstOrDefaultAsync(c => c.Id == command.Id, cancellationToken);

        if (country is null)
        {
            return null;
        }

        country.Name = command.Name;
        country.Code = command.Code;
        country.Capital = command.Capital;
        country.Area = command.Area;
        country.Population = command.Population;
        country.Description = command.Description;
        country.Latitude = command.Latitude;
        country.Longitude = command.Longitude;
        country.ContinentId = command.ContinentId;

        await _context.SaveChangesAsync(cancellationToken);

        return CountryDto.FromEntity(country);
    }
}
