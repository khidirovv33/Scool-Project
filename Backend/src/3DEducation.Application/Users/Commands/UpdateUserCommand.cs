using FluentValidation;
using Microsoft.EntityFrameworkCore;
using _3DEducation.Application.Common.Interfaces;
using _3DEducation.Application.Users.DTOs;
using ValidationException = _3DEducation.Application.Common.Exceptions.ValidationException;

namespace _3DEducation.Application.Users.Commands;

public record UpdateUserCommand(int Id, string FirstName, string LastName, int RoleId);

public class UpdateUserCommandHandler
{
    private readonly IAppDbContext _context;
    private readonly IValidator<UpdateUserCommand> _validator;

    public UpdateUserCommandHandler(IAppDbContext context, IValidator<UpdateUserCommand> validator)
    {
        _context = context;
        _validator = validator;
    }

    public async Task<UserDto?> Handle(UpdateUserCommand command, CancellationToken cancellationToken = default)
    {
        var validationResult = await _validator.ValidateAsync(command, cancellationToken);
        if (!validationResult.IsValid)
        {
            throw new ValidationException(validationResult.Errors);
        }

        var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == command.Id, cancellationToken);

        if (user is null)
        {
            return null;
        }

        var role = await _context.Roles.FirstAsync(r => r.Id == command.RoleId, cancellationToken);

        user.FirstName = command.FirstName;
        user.LastName = command.LastName;
        user.RoleId = command.RoleId;
        user.Role = role;
        user.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);

        return UserDto.FromEntity(user);
    }
}
