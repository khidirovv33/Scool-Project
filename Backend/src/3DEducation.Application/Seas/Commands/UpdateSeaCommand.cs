using FluentValidation;
using Microsoft.EntityFrameworkCore;
using _3DEducation.Application.Common.Interfaces;
using _3DEducation.Application.Seas.DTOs;
using ValidationException = _3DEducation.Application.Common.Exceptions.ValidationException;

namespace _3DEducation.Application.Seas.Commands;

public record UpdateSeaCommand(int Id, string Name, double Area, string? Description, double Latitude, double Longitude);

public class UpdateSeaCommandHandler
{
    private readonly IAppDbContext _context;
    private readonly IValidator<UpdateSeaCommand> _validator;

    public UpdateSeaCommandHandler(IAppDbContext context, IValidator<UpdateSeaCommand> validator)
    {
        _context = context;
        _validator = validator;
    }

    public async Task<SeaDto?> Handle(UpdateSeaCommand command, CancellationToken cancellationToken = default)
    {
        var validationResult = await _validator.ValidateAsync(command, cancellationToken);
        if (!validationResult.IsValid)
        {
            throw new ValidationException(validationResult.Errors);
        }

        var sea = await _context.Seas.FirstOrDefaultAsync(s => s.Id == command.Id, cancellationToken);

        if (sea is null)
        {
            return null;
        }

        sea.Name = command.Name;
        sea.Area = command.Area;
        sea.Description = command.Description;
        sea.Latitude = command.Latitude;
        sea.Longitude = command.Longitude;

        await _context.SaveChangesAsync(cancellationToken);

        return SeaDto.FromEntity(sea);
    }
}
