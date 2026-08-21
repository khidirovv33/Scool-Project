using FluentValidation;
using Microsoft.EntityFrameworkCore;
using _3DEducation.Application.Common.Interfaces;
using _3DEducation.Application.Questions.DTOs;
using _3DEducation.Domain.Entities;
using _3DEducation.Domain.Enums;
using ForbiddenAccessException = _3DEducation.Application.Common.Exceptions.ForbiddenAccessException;
using ValidationException = _3DEducation.Application.Common.Exceptions.ValidationException;

namespace _3DEducation.Application.Questions.Commands;

public record UpdateQuestionCommand(int Id, string Text, QuestionType Type, List<AnswerInput> Answers);

public class UpdateQuestionCommandHandler
{
    private readonly IAppDbContext _context;
    private readonly ICurrentUserService _currentUser;
    private readonly IValidator<UpdateQuestionCommand> _validator;

    public UpdateQuestionCommandHandler(IAppDbContext context, ICurrentUserService currentUser, IValidator<UpdateQuestionCommand> validator)
    {
        _context = context;
        _currentUser = currentUser;
        _validator = validator;
    }

    public async Task<QuestionDto?> Handle(UpdateQuestionCommand command, CancellationToken cancellationToken = default)
    {
        var validationResult = await _validator.ValidateAsync(command, cancellationToken);
        if (!validationResult.IsValid)
        {
            throw new ValidationException(validationResult.Errors);
        }

        var question = await _context.Questions
            .Include(q => q.Answers)
            .Include(q => q.LessonStep)
            .ThenInclude(s => s.Lesson)
            .FirstOrDefaultAsync(q => q.Id == command.Id, cancellationToken);

        if (question is null)
        {
            return null;
        }

        if (question.LessonStep.Lesson.TeacherId != _currentUser.UserId)
        {
            throw new ForbiddenAccessException("Вы можете изменять только свои уроки");
        }

        question.Text = command.Text;
        question.Type = command.Type;

        foreach (var answer in question.Answers.ToList())
        {
            _context.Answers.Remove(answer);
        }

        question.Answers = command.Answers.Select(a => new Answer { Text = a.Text, IsCorrect = a.IsCorrect }).ToList();

        await _context.SaveChangesAsync(cancellationToken);

        return QuestionDto.FromEntity(question);
    }
}
