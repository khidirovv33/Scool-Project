namespace _3DEducation.Domain.Entities;

public class River
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public double Length { get; set; }
    public string? Description { get; set; }
    public double Latitude { get; set; }
    public double Longitude { get; set; }
}
