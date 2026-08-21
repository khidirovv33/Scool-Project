using FluentValidation;
using _3DEducation.Application.Common.Interfaces;
using _3DEducation.Application.Lessons.DTOs;
using _3DEducation.Domain.Entities;
using ValidationException = _3DEducation.Application.Common.Exceptions.ValidationException;

namespace _3DEducation.Application.Lessons.Commands;

public record CreateLessonCommand(string Title, string? Description);

public class CreateLessonCommandHandler
{
    private readonly IAppDbContext _context;
    private readonly ICurrentUserService _currentUser;
    private readonly IValidator<CreateLessonCommand> _validator;

    public CreateLessonCommandHandler(IAppDbContext context, ICurrentUserService currentUser, IValidator<CreateLessonCommand> validator)
    {
        _context = context;
        _currentUser = currentUser;
        _validator = validator;
    }

    public async Task<LessonDto> Handle(CreateLessonCommand command, CancellationToken cancellationToken = default)
    {
        var validationResult = await _validator.ValidateAsync(command, cancellationToken);
        if (!validationResult.IsValid)
        {
            throw new ValidationException(validationResult.Errors);
        }

        var now = DateTime.UtcNow;
        var lesson = new Lesson
        {
            Title = command.Title,
            Description = command.Description,
            TeacherId = _currentUser.UserId!.Value,
            CreatedAt = now,
            UpdatedAt = now
        };

        _context.Lessons.Add(lesson);
        await _context.SaveChangesAsync(cancellationToken);

        return LessonDto.FromEntity(lesson);
    }
}
