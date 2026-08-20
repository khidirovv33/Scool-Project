using _3DEducation.Domain.Entities;

namespace _3DEducation.Application.Oceans.DTOs;

public class OceanDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public double Area { get; set; }
    public string? Description { get; set; }
    public double Latitude { get; set; }
    public double Longitude { get; set; }

    public static OceanDto FromEntity(Ocean ocean) => new()
    {
        Id = ocean.Id,
        Name = ocean.Name,
        Area = ocean.Area,
        Description = ocean.Description,
        Latitude = ocean.Latitude,
        Longitude = ocean.Longitude
    };
}
