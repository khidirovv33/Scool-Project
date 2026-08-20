using Microsoft.EntityFrameworkCore;
using _3DEducation.Application.Common.Interfaces;
using _3DEducation.Application.Search.DTOs;

namespace _3DEducation.Application.Search.Queries;

public record SearchQuery(string Term);

/// <summary>Ищет по Country, City, Mountain, River, Lake, Ocean, Sea (разделы 16, 62 ТЗ).</summary>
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
            .Select(c => new SearchResultDto { Id = c.Id, Name = c.Name, Type = "Country", Latitude = c.Latitude, Longitude = c.Longitude })
            .ToListAsync(cancellationToken);

        var cities = await _context.Cities
            .AsNoTracking()
            .Where(c => c.Name.ToLower().Contains(term))
            .Select(c => new SearchResultDto { Id = c.Id, Name = c.Name, Type = "City", Latitude = c.Latitude, Longitude = c.Longitude })
            .ToListAsync(cancellationToken);

        var mountains = await _context.Mountains
            .AsNoTracking()
            .Where(m => m.Name.ToLower().Contains(term))
            .Select(m => new SearchResultDto { Id = m.Id, Name = m.Name, Type = "Mountain", Latitude = m.Latitude, Longitude = m.Longitude })
            .ToListAsync(cancellationToken);

        var rivers = await _context.Rivers
            .AsNoTracking()
            .Where(r => r.Name.ToLower().Contains(term))
            .Select(r => new SearchResultDto { Id = r.Id, Name = r.Name, Type = "River", Latitude = r.Latitude, Longitude = r.Longitude })
            .ToListAsync(cancellationToken);

        var lakes = await _context.Lakes
            .AsNoTracking()
            .Where(l => l.Name.ToLower().Contains(term))
            .Select(l => new SearchResultDto { Id = l.Id, Name = l.Name, Type = "Lake", Latitude = l.Latitude, Longitude = l.Longitude })
            .ToListAsync(cancellationToken);

        var oceans = await _context.Oceans
            .AsNoTracking()
            .Where(o => o.Name.ToLower().Contains(term))
            .Select(o => new SearchResultDto { Id = o.Id, Name = o.Name, Type = "Ocean", Latitude = o.Latitude, Longitude = o.Longitude })
            .ToListAsync(cancellationToken);

        var seas = await _context.Seas
            .AsNoTracking()
            .Where(s => s.Name.ToLower().Contains(term))
            .Select(s => new SearchResultDto { Id = s.Id, Name = s.Name, Type = "Sea", Latitude = s.Latitude, Longitude = s.Longitude })
            .ToListAsync(cancellationToken);

        return countries.Concat(cities).Concat(mountains).Concat(rivers).Concat(lakes).Concat(oceans).Concat(seas)
            .OrderBy(r => r.Name)
            .ToList();
    }
}
