using Microsoft.EntityFrameworkCore;
using _3DEducation.Application.Common.Interfaces;

namespace _3DEducation.Application.Cities.Commands;

public record DeleteCityCommand(int Id);

public class DeleteCityCommandHandler
{
    private readonly IAppDbContext _context;

    public DeleteCityCommandHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<bool> Handle(DeleteCityCommand command, CancellationToken cancellationToken = default)
    {
        var city = await _context.Cities.FirstOrDefaultAsync(c => c.Id == command.Id, cancellationToken);

        if (city is null)
        {
            return false;
        }

        _context.Cities.Remove(city);
        await _context.SaveChangesAsync(cancellationToken);

        return true;
    }
}
