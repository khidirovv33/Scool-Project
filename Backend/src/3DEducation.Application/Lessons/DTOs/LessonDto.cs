using _3DEducation.Domain.Entities;

namespace _3DEducation.Application.Lessons.DTOs;

public class LessonDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int TeacherId { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public List<LessonStepDto> Steps { get; set; } = new();

    public static LessonDto FromEntity(Lesson lesson) => new()
    {
        Id = lesson.Id,
        Title = lesson.Title,
        Description = lesson.Description,
        TeacherId = lesson.TeacherId,
        CreatedAt = lesson.CreatedAt,
        UpdatedAt = lesson.UpdatedAt,
        Steps = lesson.Steps
            .OrderBy(s => s.Order)
            .Select(LessonStepDto.FromEntity)
            .ToList()
    };

    /// <summary>Без Steps — для списков (GET /api/lessons).</summary>
    public static LessonDto Summary(Lesson lesson) => new()
    {
        Id = lesson.Id,
        Title = lesson.Title,
        Description = lesson.Description,
        TeacherId = lesson.TeacherId,
        CreatedAt = lesson.CreatedAt,
        UpdatedAt = lesson.UpdatedAt
    };
}
