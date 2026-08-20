namespace _3DEducation.Domain.Entities;

public class Mountain
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public double Height { get; set; }
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public string? Description { get; set; }

    public int CountryId { get; set; }
    public Country Country { get; set; } = null!;
}
