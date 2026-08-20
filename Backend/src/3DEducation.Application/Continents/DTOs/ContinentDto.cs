using _3DEducation.Domain.Entities;

namespace _3DEducation.Application.Continents.DTOs;

public class ContinentDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }

    public static ContinentDto FromEntity(Continent continent) => new()
    {
        Id = continent.Id,
        Name = continent.Name,
        Description = continent.Description
    };
}
