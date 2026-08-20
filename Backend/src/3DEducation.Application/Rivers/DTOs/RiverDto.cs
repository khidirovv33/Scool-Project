using _3DEducation.Domain.Entities;

namespace _3DEducation.Application.Rivers.DTOs;

public class RiverDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public double Length { get; set; }
    public string? Description { get; set; }
    public double Latitude { get; set; }
    public double Longitude { get; set; }

    public static RiverDto FromEntity(River river) => new()
    {
        Id = river.Id,
        Name = river.Name,
        Length = river.Length,
        Description = river.Description,
        Latitude = river.Latitude,
        Longitude = river.Longitude
    };
}
