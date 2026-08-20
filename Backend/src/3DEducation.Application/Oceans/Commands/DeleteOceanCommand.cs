using Microsoft.EntityFrameworkCore;
using _3DEducation.Application.Common.Interfaces;

namespace _3DEducation.Application.Oceans.Commands;

public record DeleteOceanCommand(int Id);

public class DeleteOceanCommandHandler
{
    private readonly IAppDbContext _context;

    public DeleteOceanCommandHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<bool> Handle(DeleteOceanCommand command, CancellationToken cancellationToken = default)
    {
        var ocean = await _context.Oceans.FirstOrDefaultAsync(o => o.Id == command.Id, cancellationToken);

        if (ocean is null)
        {
            return false;
        }

        _context.Oceans.Remove(ocean);
        await _context.SaveChangesAsync(cancellationToken);

        return true;
    }
}
