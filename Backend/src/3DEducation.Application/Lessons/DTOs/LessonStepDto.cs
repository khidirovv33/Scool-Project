using _3DEducation.Domain.Entities;

namespace _3DEducation.Application.Lessons.DTOs;

public class LessonStepDto
{
    public int Id { get; set; }
    public int Order { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public float Zoom { get; set; }
    public int? ObjectId { get; set; }
    public string? ObjectType { get; set; }
    public int Duration { get; set; }
    public int LessonId { get; set; }

    public static LessonStepDto FromEntity(LessonStep step) => new()
    {
        Id = step.Id,
        Order = step.Order,
        Title = step.Title,
        Description = step.Description,
        Latitude = step.Latitude,
        Longitude = step.Longitude,
        Zoom = step.Zoom,
        ObjectId = step.ObjectId,
        ObjectType = step.ObjectType?.ToString(),
        Duration = step.Duration,
        LessonId = step.LessonId
    };
}
