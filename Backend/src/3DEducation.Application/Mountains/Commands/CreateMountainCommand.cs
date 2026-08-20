using FluentValidation;
using _3DEducation.Application.Common.Interfaces;
using _3DEducation.Application.Mountains.DTOs;
using _3DEducation.Domain.Entities;
using ValidationException = _3DEducation.Application.Common.Exceptions.ValidationException;

namespace _3DEducation.Application.Mountains.Commands;

public record CreateMountainCommand(
    string Name,
    double Height,
    double Latitude,
    double Longitude,
    string? Description,
    int CountryId);

public class CreateMountainCommandHandler
{
    private readonly IAppDbContext _context;
    private readonly IValidator<CreateMountainCommand> _validator;

    public CreateMountainCommandHandler(IAppDbContext context, IValidator<CreateMountainCommand> validator)
    {
        _context = context;
        _validator = validator;
    }

    public async Task<MountainDto> Handle(CreateMountainCommand command, CancellationToken cancellationToken = default)
    {
        var validationResult = await _validator.ValidateAsync(command, cancellationToken);
        if (!validationResult.IsValid)
        {
            throw new ValidationException(validationResult.Errors);
        }

        var mountain = new Mountain
        {
            Name = command.Name,
            Height = command.Height,
            Latitude = command.Latitude,
            Longitude = command.Longitude,
            Description = command.Description,
            CountryId = command.CountryId
        };

        _context.Mountains.Add(mountain);
        await _context.SaveChangesAsync(cancellationToken);

        return MountainDto.FromEntity(mountain);
    }
}
