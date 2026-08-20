namespace _3DEducation.Domain.Entities;

public class Country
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
    public Continent Continent { get; set; } = null!;

    public ICollection<City> Cities { get; set; } = new List<City>();
    public ICollection<Mountain> Mountains { get; set; } = new List<Mountain>();
}
