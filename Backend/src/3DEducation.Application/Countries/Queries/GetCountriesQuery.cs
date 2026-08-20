using Microsoft.EntityFrameworkCore;
using _3DEducation.Application.Common.Interfaces;
using _3DEducation.Application.Countries.DTOs;

namespace _3DEducation.Application.Countries.Queries;

public record GetCountriesQuery;

public class GetCountriesQueryHandler
{
    private readonly IAppDbContext _context;

    public GetCountriesQueryHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<List<CountryDto>> Handle(GetCountriesQuery query, CancellationToken cancellationToken = default)
    {
        var countries = await _context.Countries
            .AsNoTracking()
            .OrderBy(c => c.Name)
            .ToListAsync(cancellationToken);

        return countries.Select(CountryDto.FromEntity).ToList();
    }
}
