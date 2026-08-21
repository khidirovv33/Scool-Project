using _3DEducation.Domain.Enums;

namespace _3DEducation.Domain.Entities;

public class Question
{
    public int Id { get; set; }
    public string Text { get; set; } = string.Empty;
    public QuestionType Type { get; set; }

    public int LessonStepId { get; set; }
    public LessonStep LessonStep { get; set; } = null!;

    public ICollection<Answer> Answers { get; set; } = new List<Answer>();
}
