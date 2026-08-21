using _3DEducation.Domain.Entities;

namespace _3DEducation.Application.Questions.DTOs;

public class QuestionDto
{
    public int Id { get; set; }
    public string Text { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public int LessonStepId { get; set; }
    public List<AnswerDto> Answers { get; set; } = new();

    public static QuestionDto FromEntity(Question question) => new()
    {
        Id = question.Id,
        Text = question.Text,
        Type = question.Type.ToString(),
        LessonStepId = question.LessonStepId,
        Answers = question.Answers.Select(AnswerDto.FromEntity).ToList()
    };
}
