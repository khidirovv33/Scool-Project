using Microsoft.EntityFrameworkCore;
using _3DEducation.Application.Common.Interfaces;
using _3DEducation.Application.Countries.DTOs;

namespace _3DEducation.Application.Countries.Queries;

public record GetContinentCountriesQuery(int ContinentId);

public class GetContinentCountriesQueryHandler
{
    private readonly IAppDbContext _context;

    public GetContinentCountriesQueryHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<List<CountryDto>> Handle(GetContinentCountriesQuery query, CancellationToken cancellationToken = default)
    {
        var countries = await _context.Countries
            .AsNoTracking()
            .Where(c => c.ContinentId == query.ContinentId)
            .OrderBy(c => c.Name)
            .ToListAsync(cancellationToken);

        return countries.Select(CountryDto.FromEntity).ToList();
    }
}
