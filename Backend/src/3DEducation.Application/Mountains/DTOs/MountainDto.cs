using _3DEducation.Domain.Entities;

namespace _3DEducation.Application.Mountains.DTOs;

public class MountainDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public double Height { get; set; }
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public string? Description { get; set; }
    public int CountryId { get; set; }

    public static MountainDto FromEntity(Mountain mountain) => new()
    {
        Id = mountain.Id,
        Name = mountain.Name,
        Height = mountain.Height,
        Latitude = mountain.Latitude,
        Longitude = mountain.Longitude,
        Description = mountain.Description,
        CountryId = mountain.CountryId
    };
}
