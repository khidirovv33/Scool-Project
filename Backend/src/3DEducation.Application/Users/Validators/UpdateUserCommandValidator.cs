using FluentValidation;
using Microsoft.EntityFrameworkCore;
using _3DEducation.Application.Common.Interfaces;
using _3DEducation.Application.Users.Commands;

namespace _3DEducation.Application.Users.Validators;

public class UpdateUserCommandValidator : AbstractValidator<UpdateUserCommand>
{
    private readonly IAppDbContext _context;

    public UpdateUserCommandValidator(IAppDbContext context)
    {
        _context = context;

        RuleFor(c => c.FirstName).NotEmpty().MaximumLength(100);
        RuleFor(c => c.LastName).NotEmpty().MaximumLength(100);
        RuleFor(c => c.RoleId).MustAsync(RoleExists).WithMessage("Role does not exist");
    }

    private async Task<bool> RoleExists(int roleId, CancellationToken cancellationToken)
    {
        return await _context.Roles.AnyAsync(r => r.Id == roleId, cancellationToken);
    }
}
