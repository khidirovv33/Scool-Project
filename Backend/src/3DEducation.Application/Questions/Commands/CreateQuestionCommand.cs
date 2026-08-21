using FluentValidation;
using Microsoft.EntityFrameworkCore;
using _3DEducation.Application.Common.Interfaces;
using _3DEducation.Application.Questions.DTOs;
using _3DEducation.Domain.Entities;
using _3DEducation.Domain.Enums;
using ForbiddenAccessException = _3DEducation.Application.Common.Exceptions.ForbiddenAccessException;
using ValidationException = _3DEducation.Application.Common.Exceptions.ValidationException;

namespace _3DEducation.Application.Questions.Commands;

public record CreateQuestionCommand(int LessonStepId, string Text, QuestionType Type, List<AnswerInput> Answers);

public class CreateQuestionCommandHandler
{
    private readonly IAppDbContext _context;
    private readonly ICurrentUserService _currentUser;
    private readonly IValidator<CreateQuestionCommand> _validator;

    public CreateQuestionCommandHandler(IAppDbContext context, ICurrentUserService currentUser, IValidator<CreateQuestionCommand> validator)
    {
        _context = context;
        _currentUser = currentUser;
        _validator = validator;
    }

    public async Task<QuestionDto?> Handle(CreateQuestionCommand command, CancellationToken cancellationToken = default)
    {
        var validationResult = await _validator.ValidateAsync(command, cancellationToken);
        if (!validationResult.IsValid)
        {
            throw new ValidationException(validationResult.Errors);
        }

        var step = await _context.LessonSteps
            .Include(s => s.Lesson)
            .FirstOrDefaultAsync(s => s.Id == command.LessonStepId, cancellationToken);

        if (step is null)
        {
            return null;
        }

        if (step.Lesson.TeacherId != _currentUser.UserId)
        {
            throw new ForbiddenAccessException("Вы можете изменять только свои уроки");
        }

        var question = new Question
        {
            LessonStepId = command.LessonStepId,
            Text = command.Text,
            Type = command.Type,
            Answers = command.Answers.Select(a => new Answer { Text = a.Text, IsCorrect = a.IsCorrect }).ToList()
        };

        _context.Questions.Add(question);
        await _context.SaveChangesAsync(cancellationToken);

        return QuestionDto.FromEntity(question);
    }
}
