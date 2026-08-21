using Microsoft.EntityFrameworkCore;
using _3DEducation.Application.Common.Interfaces;

namespace _3DEducation.Application.Users.Commands;

public record DeleteUserCommand(int Id);

public class DeleteUserCommandHandler
{
    private readonly IAppDbContext _context;

    public DeleteUserCommandHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<bool> Handle(DeleteUserCommand command, CancellationToken cancellationToken = default)
    {
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == command.Id, cancellationToken);

        if (user is null)
        {
            return false;
        }

        _context.Users.Remove(user);
        await _context.SaveChangesAsync(cancellationToken);

        return true;
    }
}
