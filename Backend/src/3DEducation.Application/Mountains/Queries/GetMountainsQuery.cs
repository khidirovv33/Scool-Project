using Microsoft.EntityFrameworkCore;
using _3DEducation.Application.Common.Interfaces;
using _3DEducation.Application.Mountains.DTOs;

namespace _3DEducation.Application.Mountains.Queries;

public record GetMountainsQuery;

public class GetMountainsQueryHandler
{
    private readonly IAppDbContext _context;

    public GetMountainsQueryHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<List<MountainDto>> Handle(GetMountainsQuery query, CancellationToken cancellationToken = default)
    {
        var mountains = await _context.Mountains
            .AsNoTracking()
            .OrderBy(m => m.Name)
            .ToListAsync(cancellationToken);

        return mountains.Select(MountainDto.FromEntity).ToList();
    }
}
