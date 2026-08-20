using _3DEducation.Domain.Entities;

namespace _3DEducation.Application.Countries.DTOs;

public class CountryDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string Capital { get; set; } = string.Empty;
    public decimal Area { get; set; }
    public long Population { get; set; }
    public string? Description { get; set; }
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public int ContinentId { get; set; }

    public static CountryDto FromEntity(Country country) => new()
    {
        Id = country.Id,
        Name = country.Name,
        Code = country.Code,
        Capital = country.Capital,
        Area = country.Area,
        Population = country.Population,
        Description = country.Description,
        Latitude = country.Latitude,
        Longitude = country.Longitude,
        ContinentId = country.ContinentId
    };
}
