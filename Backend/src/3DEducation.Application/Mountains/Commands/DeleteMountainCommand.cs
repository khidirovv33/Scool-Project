using Microsoft.EntityFrameworkCore;
using _3DEducation.Application.Common.Interfaces;

namespace _3DEducation.Application.Mountains.Commands;

public record DeleteMountainCommand(int Id);

public class DeleteMountainCommandHandler
{
    private readonly IAppDbContext _context;

    public DeleteMountainCommandHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<bool> Handle(DeleteMountainCommand command, CancellationToken cancellationToken = default)
    {
        var mountain = await _context.Mountains.FirstOrDefaultAsync(m => m.Id == command.Id, cancellationToken);

        if (mountain is null)
        {
            return false;
        }

        _context.Mountains.Remove(mountain);
        await _context.SaveChangesAsync(cancellationToken);

        return true;
    }
}
