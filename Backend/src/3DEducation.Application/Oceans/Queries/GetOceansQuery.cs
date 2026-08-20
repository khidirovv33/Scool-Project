using Microsoft.EntityFrameworkCore;
using _3DEducation.Application.Common.Interfaces;
using _3DEducation.Application.Oceans.DTOs;

namespace _3DEducation.Application.Oceans.Queries;

public record GetOceansQuery;

public class GetOceansQueryHandler
{
    private readonly IAppDbContext _context;

    public GetOceansQueryHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<List<OceanDto>> Handle(GetOceansQuery query, CancellationToken cancellationToken = default)
    {
        var oceans = await _context.Oceans.AsNoTracking().OrderBy(o => o.Name).ToListAsync(cancellationToken);
        return oceans.Select(OceanDto.FromEntity).ToList();
    }
}
