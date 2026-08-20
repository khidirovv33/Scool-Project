using Microsoft.EntityFrameworkCore;
using _3DEducation.Application.Common.Interfaces;

namespace _3DEducation.Application.Rivers.Commands;

public record DeleteRiverCommand(int Id);

public class DeleteRiverCommandHandler
{
    private readonly IAppDbContext _context;

    public DeleteRiverCommandHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<bool> Handle(DeleteRiverCommand command, CancellationToken cancellationToken = default)
    {
        var river = await _context.Rivers.FirstOrDefaultAsync(r => r.Id == command.Id, cancellationToken);

        if (river is null)
        {
            return false;
        }

        _context.Rivers.Remove(river);
        await _context.SaveChangesAsync(cancellationToken);

        return true;
    }
}
