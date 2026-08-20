using Microsoft.EntityFrameworkCore;
using _3DEducation.Application.Common.Interfaces;

namespace _3DEducation.Application.Countries.Commands;

public record DeleteCountryCommand(int Id);

public class DeleteCountryCommandHandler
{
    private readonly IAppDbContext _context;

    public DeleteCountryCommandHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<bool> Handle(DeleteCountryCommand command, CancellationToken cancellationToken = default)
    {
        var country = await _context.Countries.FirstOrDefaultAsync(c => c.Id == command.Id, cancellationToken);

        if (country is null)
        {
            return false;
        }

        _context.Countries.Remove(country);
        await _context.SaveChangesAsync(cancellationToken);

        return true;
    }
}
