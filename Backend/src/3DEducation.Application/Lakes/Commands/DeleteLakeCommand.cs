using Microsoft.EntityFrameworkCore;
using _3DEducation.Application.Common.Interfaces;

namespace _3DEducation.Application.Lakes.Commands;

public record DeleteLakeCommand(int Id);

public class DeleteLakeCommandHandler
{
    private readonly IAppDbContext _context;

    public DeleteLakeCommandHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<bool> Handle(DeleteLakeCommand command, CancellationToken cancellationToken = default)
    {
        var lake = await _context.Lakes.FirstOrDefaultAsync(l => l.Id == command.Id, cancellationToken);

        if (lake is null)
        {
            return false;
        }

        _context.Lakes.Remove(lake);
        await _context.SaveChangesAsync(cancellationToken);

        return true;
    }
}
