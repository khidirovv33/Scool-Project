using FluentValidation;
using Microsoft.EntityFrameworkCore;
using _3DEducation.Application.Common.Interfaces;
using _3DEducation.Application.Lakes.DTOs;
using ValidationException = _3DEducation.Application.Common.Exceptions.ValidationException;

namespace _3DEducation.Application.Lakes.Commands;

public record UpdateLakeCommand(int Id, string Name, double Area, double Depth, string? Description, double Latitude, double Longitude);

public class UpdateLakeCommandHandler
{
    private readonly IAppDbContext _context;
    private readonly IValidator<UpdateLakeCommand> _validator;

    public UpdateLakeCommandHandler(IAppDbContext context, IValidator<UpdateLakeCommand> validator)
    {
        _context = context;
        _validator = validator;
    }

    public async Task<LakeDto?> Handle(UpdateLakeCommand command, CancellationToken cancellationToken = default)
    {
        var validationResult = await _validator.ValidateAsync(command, cancellationToken);
        if (!validationResult.IsValid)
        {
            throw new ValidationException(validationResult.Errors);
        }

        var lake = await _context.Lakes.FirstOrDefaultAsync(l => l.Id == command.Id, cancellationToken);

        if (lake is null)
        {
            return null;
        }

        lake.Name = command.Name;
        lake.Area = command.Area;
        lake.Depth = command.Depth;
        lake.Description = command.Description;
        lake.Latitude = command.Latitude;
        lake.Longitude = command.Longitude;

        await _context.SaveChangesAsync(cancellationToken);

        return LakeDto.FromEntity(lake);
    }
}
