using Microsoft.EntityFrameworkCore;
using _3DEducation.Application.Common.Interfaces;
using _3DEducation.Application.Common.Models;
using _3DEducation.Application.Countries.DTOs;

namespace _3DEducation.Application.Countries.Queries;

public record GetCountriesQuery(int Page = 1, int PageSize = 20);

public class GetCountriesQueryHandler
{
    private const int MaxPageSize = 100;

    private readonly IAppDbContext _context;

    public GetCountriesQueryHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<PagedResult<CountryDto>> Handle(GetCountriesQuery query, CancellationToken cancellationToken = default)
    {
        var page = Math.Max(1, query.Page);
        var pageSize = Math.Clamp(query.PageSize, 1, MaxPageSize);

        var baseQuery = _context.Countries.AsNoTracking().OrderBy(c => c.Name);

        var totalCount = await baseQuery.CountAsync(cancellationToken);

        var countries = await baseQuery
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<CountryDto>
        {
            Items = countries.Select(CountryDto.FromEntity).ToList(),
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount
        };
    }
}
