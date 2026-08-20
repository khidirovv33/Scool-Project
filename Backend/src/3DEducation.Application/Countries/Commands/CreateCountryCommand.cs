using _3DEducation.Application.Common.Interfaces;
using _3DEducation.Application.Countries.DTOs;
using _3DEducation.Domain.Entities;

namespace _3DEducation.Application.Countries.Commands;

public record CreateCountryCommand(
    string Name,
    string Code,
    string Capital,
    decimal Area,
    long Population,
    string? Description,
    double Latitude,
    double Longitude,
    int ContinentId);

public class CreateCountryCommandHandler
{
    private readonly IAppDbContext _context;

    public CreateCountryCommandHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<CountryDto> Handle(CreateCountryCommand command, CancellationToken cancellationToken = default)
    {
        var country = new Country
        {
            Name = command.Name,
            Code = command.Code,
            Capital = command.Capital,
            Area = command.Area,
            Population = command.Population,
            Description = command.Description,
            Latitude = command.Latitude,
            Longitude = command.Longitude,
            ContinentId = command.ContinentId
        };

        _context.Countries.Add(country);
        await _context.SaveChangesAsync(cancellationToken);

        return CountryDto.FromEntity(country);
    }
}
