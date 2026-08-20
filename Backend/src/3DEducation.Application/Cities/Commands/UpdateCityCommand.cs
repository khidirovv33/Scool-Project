using FluentValidation;
using Microsoft.EntityFrameworkCore;
using _3DEducation.Application.Cities.DTOs;
using _3DEducation.Application.Common.Interfaces;
using ValidationException = _3DEducation.Application.Common.Exceptions.ValidationException;

namespace _3DEducation.Application.Cities.Commands;

public record UpdateCityCommand(
    int Id,
    string Name,
    int CountryId,
    long Population,
    double Latitude,
    double Longitude,
    string? Description);

public class UpdateCityCommandHandler
{
    private readonly IAppDbContext _context;
    private readonly IValidator<UpdateCityCommand> _validator;

    public UpdateCityCommandHandler(IAppDbContext context, IValidator<UpdateCityCommand> validator)
    {
        _context = context;
        _validator = validator;
    }

    public async Task<CityDto?> Handle(UpdateCityCommand command, CancellationToken cancellationToken = default)
    {
        var validationResult = await _validator.ValidateAsync(command, cancellationToken);
        if (!validationResult.IsValid)
        {
            throw new ValidationException(validationResult.Errors);
        }

        var city = await _context.Cities.FirstOrDefaultAsync(c => c.Id == command.Id, cancellationToken);

        if (city is null)
        {
            return null;
        }

        city.Name = command.Name;
        city.CountryId = command.CountryId;
        city.Population = command.Population;
        city.Latitude = command.Latitude;
        city.Longitude = command.Longitude;
        city.Description = command.Description;

        await _context.SaveChangesAsync(cancellationToken);

        return CityDto.FromEntity(city);
    }
}
