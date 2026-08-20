using Microsoft.EntityFrameworkCore;
using _3DEducation.Application.Cities.DTOs;
using _3DEducation.Application.Common.Interfaces;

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

    public UpdateCityCommandHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<CityDto?> Handle(UpdateCityCommand command, CancellationToken cancellationToken = default)
    {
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
