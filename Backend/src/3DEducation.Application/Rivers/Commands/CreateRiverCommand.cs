using FluentValidation;
using _3DEducation.Application.Common.Interfaces;
using _3DEducation.Application.Rivers.DTOs;
using _3DEducation.Domain.Entities;
using ValidationException = _3DEducation.Application.Common.Exceptions.ValidationException;

namespace _3DEducation.Application.Rivers.Commands;

public record CreateRiverCommand(string Name, double Length, string? Description, double Latitude, double Longitude);

public class CreateRiverCommandHandler
{
    private readonly IAppDbContext _context;
    private readonly IValidator<CreateRiverCommand> _validator;

    public CreateRiverCommandHandler(IAppDbContext context, IValidator<CreateRiverCommand> validator)
    {
        _context = context;
        _validator = validator;
    }

    public async Task<RiverDto> Handle(CreateRiverCommand command, CancellationToken cancellationToken = default)
    {
        var validationResult = await _validator.ValidateAsync(command, cancellationToken);
        if (!validationResult.IsValid)
        {
            throw new ValidationException(validationResult.Errors);
        }

        var river = new River
        {
            Name = command.Name,
            Length = command.Length,
            Description = command.Description,
            Latitude = command.Latitude,
            Longitude = command.Longitude
        };

        _context.Rivers.Add(river);
        await _context.SaveChangesAsync(cancellationToken);

        return RiverDto.FromEntity(river);
    }
}
