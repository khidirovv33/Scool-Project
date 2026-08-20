using FluentValidation;
using Microsoft.EntityFrameworkCore;
using _3DEducation.Application.Common.Interfaces;
using _3DEducation.Application.Mountains.DTOs;
using ValidationException = _3DEducation.Application.Common.Exceptions.ValidationException;

namespace _3DEducation.Application.Mountains.Commands;

public record UpdateMountainCommand(
    int Id,
    string Name,
    double Height,
    double Latitude,
    double Longitude,
    string? Description,
    int CountryId);

public class UpdateMountainCommandHandler
{
    private readonly IAppDbContext _context;
    private readonly IValidator<UpdateMountainCommand> _validator;

    public UpdateMountainCommandHandler(IAppDbContext context, IValidator<UpdateMountainCommand> validator)
    {
        _context = context;
        _validator = validator;
    }

    public async Task<MountainDto?> Handle(UpdateMountainCommand command, CancellationToken cancellationToken = default)
    {
        var validationResult = await _validator.ValidateAsync(command, cancellationToken);
        if (!validationResult.IsValid)
        {
            throw new ValidationException(validationResult.Errors);
        }

        var mountain = await _context.Mountains.FirstOrDefaultAsync(m => m.Id == command.Id, cancellationToken);

        if (mountain is null)
        {
            return null;
        }

        mountain.Name = command.Name;
        mountain.Height = command.Height;
        mountain.Latitude = command.Latitude;
        mountain.Longitude = command.Longitude;
        mountain.Description = command.Description;
        mountain.CountryId = command.CountryId;

        await _context.SaveChangesAsync(cancellationToken);

        return MountainDto.FromEntity(mountain);
    }
}
