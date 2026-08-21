using _3DEducation.Domain.Entities;

namespace _3DEducation.Application.Questions.DTOs;

public class AnswerDto
{
    public int Id { get; set; }
    public string Text { get; set; } = string.Empty;
    public bool IsCorrect { get; set; }

    public static AnswerDto FromEntity(Answer answer) => new()
    {
        Id = answer.Id,
        Text = answer.Text,
        IsCorrect = answer.IsCorrect
    };
}
