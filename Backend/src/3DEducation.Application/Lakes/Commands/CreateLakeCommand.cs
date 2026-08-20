using FluentValidation;
using _3DEducation.Application.Common.Interfaces;
using _3DEducation.Application.Lakes.DTOs;
using _3DEducation.Domain.Entities;
using ValidationException = _3DEducation.Application.Common.Exceptions.ValidationException;

namespace _3DEducation.Application.Lakes.Commands;

public record CreateLakeCommand(string Name, double Area, double Depth, string? Description, double Latitude, double Longitude);

public class CreateLakeCommandHandler
{
    private readonly IAppDbContext _context;
    private readonly IValidator<CreateLakeCommand> _validator;

    public CreateLakeCommandHandler(IAppDbContext context, IValidator<CreateLakeCommand> validator)
    {
        _context = context;
        _validator = validator;
    }

    public async Task<LakeDto> Handle(CreateLakeCommand command, CancellationToken cancellationToken = default)
    {
        var validationResult = await _validator.ValidateAsync(command, cancellationToken);
        if (!validationResult.IsValid)
        {
            throw new ValidationException(validationResult.Errors);
        }

        var lake = new Lake
        {
            Name = command.Name,
            Area = command.Area,
            Depth = command.Depth,
            Description = command.Description,
            Latitude = command.Latitude,
            Longitude = command.Longitude
        };

        _context.Lakes.Add(lake);
        await _context.SaveChangesAsync(cancellationToken);

        return LakeDto.FromEntity(lake);
    }
}
