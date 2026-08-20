using Microsoft.EntityFrameworkCore;
using _3DEducation.Application.Common.Interfaces;
using _3DEducation.Application.Rivers.DTOs;

namespace _3DEducation.Application.Rivers.Queries;

public record GetRiversQuery;

public class GetRiversQueryHandler
{
    private readonly IAppDbContext _context;

    public GetRiversQueryHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<List<RiverDto>> Handle(GetRiversQuery query, CancellationToken cancellationToken = default)
    {
        var rivers = await _context.Rivers
            .AsNoTracking()
            .OrderBy(r => r.Name)
            .ToListAsync(cancellationToken);

        return rivers.Select(RiverDto.FromEntity).ToList();
    }
}
