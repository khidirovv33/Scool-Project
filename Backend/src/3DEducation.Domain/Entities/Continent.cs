namespace _3DEducation.Domain.Entities;

public class Continent
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }

    public ICollection<Country> Countries { get; set; } = new List<Country>();
}
