namespace _3DEducation.Domain.Entities;

public class Lesson
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public int TeacherId { get; set; }
    public User Teacher { get; set; } = null!;

    public ICollection<LessonStep> Steps { get; set; } = new List<LessonStep>();
}
