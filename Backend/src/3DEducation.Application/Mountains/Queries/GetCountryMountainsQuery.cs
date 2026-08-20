using Microsoft.EntityFrameworkCore;
using _3DEducation.Application.Common.Interfaces;
using _3DEducation.Application.Mountains.DTOs;

namespace _3DEducation.Application.Mountains.Queries;

public record GetCountryMountainsQuery(int CountryId);

public class GetCountryMountainsQueryHandler
{
    private readonly IAppDbContext _context;

    public GetCountryMountainsQueryHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<List<MountainDto>> Handle(GetCountryMountainsQuery query, CancellationToken cancellationToken = default)
    {
        var mountains = await _context.Mountains
            .AsNoTracking()
            .Where(m => m.CountryId == query.CountryId)
            .OrderBy(m => m.Name)
            .ToListAsync(cancellationToken);

        return mountains.Select(MountainDto.FromEntity).ToList();
    }
}
