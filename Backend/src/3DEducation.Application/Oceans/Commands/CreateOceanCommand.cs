using FluentValidation;
using _3DEducation.Application.Common.Interfaces;
using _3DEducation.Application.Oceans.DTOs;
using _3DEducation.Domain.Entities;
using ValidationException = _3DEducation.Application.Common.Exceptions.ValidationException;

namespace _3DEducation.Application.Oceans.Commands;

public record CreateOceanCommand(string Name, double Area, string? Description, double Latitude, double Longitude);

public class CreateOceanCommandHandler
{
    private readonly IAppDbContext _context;
    private readonly IValidator<CreateOceanCommand> _validator;

    public CreateOceanCommandHandler(IAppDbContext context, IValidator<CreateOceanCommand> validator)
    {
        _context = context;
        _validator = validator;
    }

    public async Task<OceanDto> Handle(CreateOceanCommand command, CancellationToken cancellationToken = default)
    {
        var validationResult = await _validator.ValidateAsync(command, cancellationToken);
        if (!validationResult.IsValid)
        {
            throw new ValidationException(validationResult.Errors);
        }

        var ocean = new Ocean
        {
            Name = command.Name,
            Area = command.Area,
            Description = command.Description,
            Latitude = command.Latitude,
            Longitude = command.Longitude
        };

        _context.Oceans.Add(ocean);
        await _context.SaveChangesAsync(cancellationToken);

        return OceanDto.FromEntity(ocean);
    }
}
