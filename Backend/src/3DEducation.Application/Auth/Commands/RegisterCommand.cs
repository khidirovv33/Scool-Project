using FluentValidation;
using Microsoft.EntityFrameworkCore;
using _3DEducation.Application.Common.Interfaces;
using _3DEducation.Application.Users.DTOs;
using _3DEducation.Domain.Constants;
using _3DEducation.Domain.Entities;
using ValidationException = _3DEducation.Application.Common.Exceptions.ValidationException;

namespace _3DEducation.Application.Auth.Commands;

public record RegisterCommand(string FirstName, string LastName, string Email, string Password);

public class RegisterCommandHandler
{
    private readonly IAppDbContext _context;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IValidator<RegisterCommand> _validator;

    public RegisterCommandHandler(IAppDbContext context, IPasswordHasher passwordHasher, IValidator<RegisterCommand> validator)
    {
        _context = context;
        _passwordHasher = passwordHasher;
        _validator = validator;
    }

    public async Task<UserDto> Handle(RegisterCommand command, CancellationToken cancellationToken = default)
    {
        var validationResult = await _validator.ValidateAsync(command, cancellationToken);
        if (!validationResult.IsValid)
        {
            throw new ValidationException(validationResult.Errors);
        }

        var teacherRole = await _context.Roles.FirstAsync(r => r.Name == RoleNames.Teacher, cancellationToken);

        var now = DateTime.UtcNow;
        var user = new User
        {
            FirstName = command.FirstName,
            LastName = command.LastName,
            Email = command.Email,
            PasswordHash = _passwordHasher.Hash(command.Password),
            RoleId = teacherRole.Id,
            Role = teacherRole,
            CreatedAt = now,
            UpdatedAt = now
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync(cancellationToken);

        return UserDto.FromEntity(user);
    }
}
