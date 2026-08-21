using FluentValidation;
using Microsoft.EntityFrameworkCore;
using _3DEducation.Application.Common.Interfaces;
using _3DEducation.Application.Lessons.DTOs;
using _3DEducation.Domain.Enums;
using ForbiddenAccessException = _3DEducation.Application.Common.Exceptions.ForbiddenAccessException;
using ValidationException = _3DEducation.Application.Common.Exceptions.ValidationException;

namespace _3DEducation.Application.Lessons.Commands;

public record UpdateLessonStepCommand(
    int Id,
    int Order,
    string Title,
    string? Description,
    double Latitude,
    double Longitude,
    float Zoom,
    int? ObjectId,
    GeoObjectType? ObjectType,
    int Duration);

public class UpdateLessonStepCommandHandler
{
    private readonly IAppDbContext _context;
    private readonly ICurrentUserService _currentUser;
    private readonly IValidator<UpdateLessonStepCommand> _validator;

    public UpdateLessonStepCommandHandler(IAppDbContext context, ICurrentUserService currentUser, IValidator<UpdateLessonStepCommand> validator)
    {
        _context = context;
        _currentUser = currentUser;
        _validator = validator;
    }

    public async Task<LessonStepDto?> Handle(UpdateLessonStepCommand command, CancellationToken cancellationToken = default)
    {
        var validationResult = await _validator.ValidateAsync(command, cancellationToken);
        if (!validationResult.IsValid)
        {
            throw new ValidationException(validationResult.Errors);
        }

        var step = await _context.LessonSteps
            .Include(s => s.Lesson)
            .FirstOrDefaultAsync(s => s.Id == command.Id, cancellationToken);

        if (step is null)
        {
            return null;
        }

        if (step.Lesson.TeacherId != _currentUser.UserId)
        {
            throw new ForbiddenAccessException("Вы можете изменять только свои уроки");
        }

        step.Order = command.Order;
        step.Title = command.Title;
        step.Description = command.Description;
        step.Latitude = command.Latitude;
        step.Longitude = command.Longitude;
        step.Zoom = command.Zoom;
        step.ObjectId = command.ObjectId;
        step.ObjectType = command.ObjectType;
        step.Duration = command.Duration;
        step.Lesson.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);

        return LessonStepDto.FromEntity(step);
    }
}
