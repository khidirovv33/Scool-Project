using _3DEducation.Domain.Entities;

namespace _3DEducation.Application.Lakes.DTOs;

public class LakeDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public double Area { get; set; }
    public double Depth { get; set; }
    public string? Description { get; set; }
    public double Latitude { get; set; }
    public double Longitude { get; set; }

    public static LakeDto FromEntity(Lake lake) => new()
    {
        Id = lake.Id,
        Name = lake.Name,
        Area = lake.Area,
        Depth = lake.Depth,
        Description = lake.Description,
        Latitude = lake.Latitude,
        Longitude = lake.Longitude
    };
}
