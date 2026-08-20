using _3DEducation.Domain.Entities;

namespace _3DEducation.Application.Seas.DTOs;

public class SeaDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public double Area { get; set; }
    public string? Description { get; set; }
    public double Latitude { get; set; }
    public double Longitude { get; set; }

    public static SeaDto FromEntity(Sea sea) => new()
    {
        Id = sea.Id,
        Name = sea.Name,
        Area = sea.Area,
        Description = sea.Description,
        Latitude = sea.Latitude,
        Longitude = sea.Longitude
    };
}
