using FluentValidation;
using Microsoft.EntityFrameworkCore;
using _3DEducation.Application.Common.Interfaces;
using _3DEducation.Application.Lessons.DTOs;
using ForbiddenAccessException = _3DEducation.Application.Common.Exceptions.ForbiddenAccessException;
using ValidationException = _3DEducation.Application.Common.Exceptions.ValidationException;

namespace _3DEducation.Application.Lessons.Commands;

public record UpdateLessonCommand(int Id, string Title, string? Description);

public class UpdateLessonCommandHandler
{
    private readonly IAppDbContext _context;
    private readonly ICurrentUserService _currentUser;
    private readonly IValidator<UpdateLessonCommand> _validator;

    public UpdateLessonCommandHandler(IAppDbContext context, ICurrentUserService currentUser, IValidator<UpdateLessonCommand> validator)
    {
        _context = context;
        _currentUser = currentUser;
        _validator = validator;
    }

    public async Task<LessonDto?> Handle(UpdateLessonCommand command, CancellationToken cancellationToken = default)
    {
        var validationResult = await _validator.ValidateAsync(command, cancellationToken);
        if (!validationResult.IsValid)
        {
            throw new ValidationException(validationResult.Errors);
        }

        var lesson = await _context.Lessons
            .Include(l => l.Steps)
            .FirstOrDefaultAsync(l => l.Id == command.Id, cancellationToken);

        if (lesson is null)
        {
            return null;
        }

        if (lesson.TeacherId != _currentUser.UserId)
        {
            throw new ForbiddenAccessException("Вы можете изменять только свои уроки");
        }

        lesson.Title = command.Title;
        lesson.Description = command.Description;
        lesson.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);

        return LessonDto.FromEntity(lesson);
    }
}
