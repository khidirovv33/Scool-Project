using FluentValidation;
using Microsoft.EntityFrameworkCore;
using _3DEducation.Application.Common.Interfaces;
using _3DEducation.Application.Rivers.DTOs;
using ValidationException = _3DEducation.Application.Common.Exceptions.ValidationException;

namespace _3DEducation.Application.Rivers.Commands;

public record UpdateRiverCommand(int Id, string Name, double Length, string? Description, double Latitude, double Longitude);

public class UpdateRiverCommandHandler
{
    private readonly IAppDbContext _context;
    private readonly IValidator<UpdateRiverCommand> _validator;

    public UpdateRiverCommandHandler(IAppDbContext context, IValidator<UpdateRiverCommand> validator)
    {
        _context = context;
        _validator = validator;
    }

    public async Task<RiverDto?> Handle(UpdateRiverCommand command, CancellationToken cancellationToken = default)
    {
        var validationResult = await _validator.ValidateAsync(command, cancellationToken);
        if (!validationResult.IsValid)
        {
            throw new ValidationException(validationResult.Errors);
        }

        var river = await _context.Rivers.FirstOrDefaultAsync(r => r.Id == command.Id, cancellationToken);

        if (river is null)
        {
            return null;
        }

        river.Name = command.Name;
        river.Length = command.Length;
        river.Description = command.Description;
        river.Latitude = command.Latitude;
        river.Longitude = command.Longitude;

        await _context.SaveChangesAsync(cancellationToken);

        return RiverDto.FromEntity(river);
    }
}
