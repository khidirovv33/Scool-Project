using Microsoft.EntityFrameworkCore;
using _3DEducation.Application.Cities.DTOs;
using _3DEducation.Application.Common.Interfaces;

namespace _3DEducation.Application.Cities.Queries;

public record GetCountryCitiesQuery(int CountryId);

public class GetCountryCitiesQueryHandler
{
    private readonly IAppDbContext _context;

    public GetCountryCitiesQueryHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<List<CityDto>> Handle(GetCountryCitiesQuery query, CancellationToken cancellationToken = default)
    {
        var cities = await _context.Cities
            .AsNoTracking()
            .Where(c => c.CountryId == query.CountryId)
            .OrderBy(c => c.Name)
            .ToListAsync(cancellationToken);

        return cities.Select(CityDto.FromEntity).ToList();
    }
}
