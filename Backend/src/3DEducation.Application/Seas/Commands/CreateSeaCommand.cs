using FluentValidation;
using _3DEducation.Application.Common.Interfaces;
using _3DEducation.Application.Seas.DTOs;
using _3DEducation.Domain.Entities;
using ValidationException = _3DEducation.Application.Common.Exceptions.ValidationException;

namespace _3DEducation.Application.Seas.Commands;

public record CreateSeaCommand(string Name, double Area, string? Description, double Latitude, double Longitude);

public class CreateSeaCommandHandler
{
    private readonly IAppDbContext _context;
    private readonly IValidator<CreateSeaCommand> _validator;

    public CreateSeaCommandHandler(IAppDbContext context, IValidator<CreateSeaCommand> validator)
    {
        _context = context;
        _validator = validator;
    }

    public async Task<SeaDto> Handle(CreateSeaCommand command, CancellationToken cancellationToken = default)
    {
        var validationResult = await _validator.ValidateAsync(command, cancellationToken);
        if (!validationResult.IsValid)
        {
            throw new ValidationException(validationResult.Errors);
        }

        var sea = new Sea
        {
            Name = command.Name,
            Area = command.Area,
            Description = command.Description,
            Latitude = command.Latitude,
            Longitude = command.Longitude
        };

        _context.Seas.Add(sea);
        await _context.SaveChangesAsync(cancellationToken);

        return SeaDto.FromEntity(sea);
    }
}
