using FluentValidation;
using Microsoft.EntityFrameworkCore;
using _3DEducation.Application.Common.Interfaces;
using _3DEducation.Application.Lessons.Commands;
using _3DEducation.Domain.Enums;

namespace _3DEducation.Application.Lessons.Validators;

public class CreateLessonStepCommandValidator : AbstractValidator<CreateLessonStepCommand>
{
    private readonly IAppDbContext _context;

    public CreateLessonStepCommandValidator(IAppDbContext context)
    {
        _context = context;

        RuleFor(c => c.Title).NotEmpty().MaximumLength(200);
        RuleFor(c => c.Order).GreaterThanOrEqualTo(1);
        RuleFor(c => c.Latitude).InclusiveBetween(-90, 90);
        RuleFor(c => c.Longitude).InclusiveBetween(-180, 180);
        RuleFor(c => c.Zoom).GreaterThan(0);
        RuleFor(c => c.Duration).GreaterThanOrEqualTo(0);

        RuleFor(c => c)
            .MustAsync(ReferencedObjectExists)
            .WithName("ObjectId")
            .WithMessage("Referenced geo object does not exist");
    }

    private async Task<bool> ReferencedObjectExists(CreateLessonStepCommand command, CancellationToken cancellationToken)
    {
        if (command.ObjectId is null || command.ObjectType is null)
        {
            return true;
        }

        return command.ObjectType.Value switch
        {
            GeoObjectType.Country => await _context.Countries.AnyAsync(x => x.Id == command.ObjectId, cancellationToken),
            GeoObjectType.City => await _context.Cities.AnyAsync(x => x.Id == command.ObjectId, cancellationToken),
            GeoObjectType.Mountain => await _context.Mountains.AnyAsync(x => x.Id == command.ObjectId, cancellationToken),
            GeoObjectType.River => await _context.Rivers.AnyAsync(x => x.Id == command.ObjectId, cancellationToken),
            GeoObjectType.Lake => await _context.Lakes.AnyAsync(x => x.Id == command.ObjectId, cancellationToken),
            GeoObjectType.Ocean => await _context.Oceans.AnyAsync(x => x.Id == command.ObjectId, cancellationToken),
            GeoObjectType.Sea => await _context.Seas.AnyAsync(x => x.Id == command.ObjectId, cancellationToken),
            _ => false
        };
    }
}
