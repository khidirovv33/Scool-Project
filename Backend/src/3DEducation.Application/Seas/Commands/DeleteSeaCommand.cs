using Microsoft.EntityFrameworkCore;
using _3DEducation.Application.Common.Interfaces;

namespace _3DEducation.Application.Seas.Commands;

public record DeleteSeaCommand(int Id);

public class DeleteSeaCommandHandler
{
    private readonly IAppDbContext _context;

    public DeleteSeaCommandHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<bool> Handle(DeleteSeaCommand command, CancellationToken cancellationToken = default)
    {
        var sea = await _context.Seas.FirstOrDefaultAsync(s => s.Id == command.Id, cancellationToken);

        if (sea is null)
        {
            return false;
        }

        _context.Seas.Remove(sea);
        await _context.SaveChangesAsync(cancellationToken);

        return true;
    }
}
