using _3DEducation.Domain.Enums;

namespace _3DEducation.Domain.Entities;

public class LessonStep
{
    public int Id { get; set; }
    public int Order { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public float Zoom { get; set; }
    public int? ObjectId { get; set; }
    public GeoObjectType? ObjectType { get; set; }
    public int Duration { get; set; }

    public int LessonId { get; set; }
    public Lesson Lesson { get; set; } = null!;

    public ICollection<Question> Questions { get; set; } = new List<Question>();
}
