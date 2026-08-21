using FluentValidation;
using Microsoft.EntityFrameworkCore;
using _3DEducation.Application.Common.Interfaces;
using _3DEducation.Application.Lessons.DTOs;
using _3DEducation.Domain.Entities;
using _3DEducation.Domain.Enums;
using ForbiddenAccessException = _3DEducation.Application.Common.Exceptions.ForbiddenAccessException;
using ValidationException = _3DEducation.Application.Common.Exceptions.ValidationException;

namespace _3DEducation.Application.Lessons.Commands;

public record CreateLessonStepCommand(
    int LessonId,
    int Order,
    string Title,
    string? Description,
    double Latitude,
    double Longitude,
    float Zoom,
    int? ObjectId,
    GeoObjectType? ObjectType,
    int Duration);

public class CreateLessonStepCommandHandler
{
    private readonly IAppDbContext _context;
    private readonly ICurrentUserService _currentUser;
    private readonly IValidator<CreateLessonStepCommand> _validator;

    public CreateLessonStepCommandHandler(IAppDbContext context, ICurrentUserService currentUser, IValidator<CreateLessonStepCommand> validator)
    {
        _context = context;
        _currentUser = currentUser;
        _validator = validator;
    }

    public async Task<LessonStepDto?> Handle(CreateLessonStepCommand command, CancellationToken cancellationToken = default)
    {
        var validationResult = await _validator.ValidateAsync(command, cancellationToken);
        if (!validationResult.IsValid)
        {
            throw new ValidationException(validationResult.Errors);
        }

        var lesson = await _context.Lessons.FirstOrDefaultAsync(l => l.Id == command.LessonId, cancellationToken);

        if (lesson is null)
        {
            return null;
        }

        if (lesson.TeacherId != _currentUser.UserId)
        {
            throw new ForbiddenAccessException("Вы можете изменять только свои уроки");
        }

        var step = new LessonStep
        {
            LessonId = command.LessonId,
            Order = command.Order,
            Title = command.Title,
            Description = command.Description,
            Latitude = command.Latitude,
            Longitude = command.Longitude,
            Zoom = command.Zoom,
            ObjectId = command.ObjectId,
            ObjectType = command.ObjectType,
            Duration = command.Duration
        };

        _context.LessonSteps.Add(step);
        lesson.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync(cancellationToken);

        return LessonStepDto.FromEntity(step);
    }
}
