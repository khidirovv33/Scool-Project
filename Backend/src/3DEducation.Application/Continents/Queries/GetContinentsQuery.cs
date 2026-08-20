using Microsoft.EntityFrameworkCore;
using _3DEducation.Application.Common.Interfaces;
using _3DEducation.Application.Continents.DTOs;

namespace _3DEducation.Application.Continents.Queries;

public record GetContinentsQuery;

public class GetContinentsQueryHandler
{
    private readonly IAppDbContext _context;

    public GetContinentsQueryHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<List<ContinentDto>> Handle(GetContinentsQuery query, CancellationToken cancellationToken = default)
    {
        var continents = await _context.Continents
            .AsNoTracking()
            .OrderBy(c => c.Name)
            .ToListAsync(cancellationToken);

        return continents.Select(ContinentDto.FromEntity).ToList();
    }
}
