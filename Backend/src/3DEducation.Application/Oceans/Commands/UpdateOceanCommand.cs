using FluentValidation;
using Microsoft.EntityFrameworkCore;
using _3DEducation.Application.Common.Interfaces;
using _3DEducation.Application.Oceans.DTOs;
using ValidationException = _3DEducation.Application.Common.Exceptions.ValidationException;

namespace _3DEducation.Application.Oceans.Commands;

public record UpdateOceanCommand(int Id, string Name, double Area, string? Description, double Latitude, double Longitude);

public class UpdateOceanCommandHandler
{
    private readonly IAppDbContext _context;
    private readonly IValidator<UpdateOceanCommand> _validator;

    public UpdateOceanCommandHandler(IAppDbContext context, IValidator<UpdateOceanCommand> validator)
    {
        _context = context;
        _validator = validator;
    }

    public async Task<OceanDto?> Handle(UpdateOceanCommand command, CancellationToken cancellationToken = default)
    {
        var validationResult = await _validator.ValidateAsync(command, cancellationToken);
        if (!validationResult.IsValid)
        {
            throw new ValidationException(validationResult.Errors);
        }

        var ocean = await _context.Oceans.FirstOrDefaultAsync(o => o.Id == command.Id, cancellationToken);

        if (ocean is null)
        {
            return null;
        }

        ocean.Name = command.Name;
        ocean.Area = command.Area;
        ocean.Description = command.Description;
        ocean.Latitude = command.Latitude;
        ocean.Longitude = command.Longitude;

        await _context.SaveChangesAsync(cancellationToken);

        return OceanDto.FromEntity(ocean);
    }
}
