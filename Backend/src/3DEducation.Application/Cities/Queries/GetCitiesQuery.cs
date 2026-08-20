using Microsoft.EntityFrameworkCore;
using _3DEducation.Application.Cities.DTOs;
using _3DEducation.Application.Common.Interfaces;

namespace _3DEducation.Application.Cities.Queries;

public record GetCitiesQuery;

public class GetCitiesQueryHandler
{
    private readonly IAppDbContext _context;

    public GetCitiesQueryHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<List<CityDto>> Handle(GetCitiesQuery query, CancellationToken cancellationToken = default)
    {
        var cities = await _context.Cities
            .AsNoTracking()
            .OrderBy(c => c.Name)
            .ToListAsync(cancellationToken);

        return cities.Select(CityDto.FromEntity).ToList();
    }
}
