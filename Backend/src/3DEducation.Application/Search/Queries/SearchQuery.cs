using Microsoft.EntityFrameworkCore;
using _3DEducation.Application.Common.Interfaces;
using _3DEducation.Application.Search.DTOs;

namespace _3DEducation.Application.Search.Queries;

public record SearchQuery(string Term);

/// <summary>
/// Ищет по Country и City (раздел 62 ТЗ). Mountain/River/Lake/Ocean/Sea добавятся вместе с сущностями в Phase 3.
/// </summary>
public class SearchQueryHandler
{
    private readonly IAppDbContext _context;

    public SearchQueryHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<List<SearchResultDto>> Handle(SearchQuery query, CancellationToken cancellationToken = default)
    {
        var term = query.Term?.Trim().ToLower() ?? string.Empty;

        if (term.Length == 0)
        {
            return new List<SearchResultDto>();
        }

        var countries = await _context.Countries
            .AsNoTracking()
            .Where(c => c.Name.ToLower().Contains(term) || c.Capital.ToLower().Contains(term))
            .Select(c => new SearchResultDto
            {
                Id = c.Id,
                Name = c.Name,
                Type = "Country",
                Latitude = c.Latitude,
                Longitude = c.Longitude
            })
            .ToListAsync(cancellationToken);

        var cities = await _context.Cities
            .AsNoTracking()
            .Where(c => c.Name.ToLower().Contains(term))
            .Select(c => new SearchResultDto
            {
                Id = c.Id,
                Name = c.Name,
                Type = "City",
                Latitude = c.Latitude,
                Longitude = c.Longitude
            })
            .ToListAsync(cancellationToken);

        return countries.Concat(cities)
            .OrderBy(r => r.Name)
            .ToList();
    }
}
