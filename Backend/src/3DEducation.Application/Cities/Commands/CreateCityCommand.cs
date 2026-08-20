using FluentValidation;
using _3DEducation.Application.Cities.DTOs;
using _3DEducation.Application.Common.Interfaces;
using _3DEducation.Domain.Entities;
using ValidationException = _3DEducation.Application.Common.Exceptions.ValidationException;

namespace _3DEducation.Application.Cities.Commands;

public record CreateCityCommand(
    string Name,
    int CountryId,
    long Population,
    double Latitude,
    double Longitude,
    string? Description);

public class CreateCityCommandHandler
{
    private readonly IAppDbContext _context;
    private readonly IValidator<CreateCityCommand> _validator;

    public CreateCityCommandHandler(IAppDbContext context, IValidator<CreateCityCommand> validator)
    {
        _context = context;
        _validator = validator;
    }

    public async Task<CityDto> Handle(CreateCityCommand command, CancellationToken cancellationToken = default)
    {
        var validationResult = await _validator.ValidateAsync(command, cancellationToken);
        if (!validationResult.IsValid)
        {
            throw new ValidationException(validationResult.Errors);
        }

        var city = new City
        {
            Name = command.Name,
            CountryId = command.CountryId,
            Population = command.Population,
            Latitude = command.Latitude,
            Longitude = command.Longitude,
            Description = command.Description
        };

        _context.Cities.Add(city);
        await _context.SaveChangesAsync(cancellationToken);

        return CityDto.FromEntity(city);
    }
}
