using _3DEducation.Domain.Entities;

namespace _3DEducation.Application.Cities.DTOs;

public class CityDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int CountryId { get; set; }
    public long Population { get; set; }
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public string? Description { get; set; }

    public static CityDto FromEntity(City city) => new()
    {
        Id = city.Id,
        Name = city.Name,
        CountryId = city.CountryId,
        Population = city.Population,
        Latitude = city.Latitude,
        Longitude = city.Longitude,
        Description = city.Description
    };
}
