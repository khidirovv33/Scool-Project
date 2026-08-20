using Microsoft.EntityFrameworkCore;
using _3DEducation.Application.Common.Interfaces;
using _3DEducation.Application.Seas.DTOs;

namespace _3DEducation.Application.Seas.Queries;

public record GetSeasQuery;

public class GetSeasQueryHandler
{
    private readonly IAppDbContext _context;

    public GetSeasQueryHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<List<SeaDto>> Handle(GetSeasQuery query, CancellationToken cancellationToken = default)
    {
        var seas = await _context.Seas.AsNoTracking().OrderBy(s => s.Name).ToListAsync(cancellationToken);
        return seas.Select(SeaDto.FromEntity).ToList();
    }
}
