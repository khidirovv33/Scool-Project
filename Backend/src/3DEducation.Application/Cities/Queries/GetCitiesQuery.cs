using Microsoft.EntityFrameworkCore;
using _3DEducation.Application.Cities.DTOs;
using _3DEducation.Application.Common.Interfaces;
using _3DEducation.Application.Common.Models;

namespace _3DEducation.Application.Cities.Queries;

public record GetCitiesQuery(int Page = 1, int PageSize = 20);

public class GetCitiesQueryHandler
{
    private const int MaxPageSize = 100;

    private readonly IAppDbContext _context;

    public GetCitiesQueryHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<PagedResult<CityDto>> Handle(GetCitiesQuery query, CancellationToken cancellationToken = default)
    {
        var page = Math.Max(1, query.Page);
        var pageSize = Math.Clamp(query.PageSize, 1, MaxPageSize);

        var baseQuery = _context.Cities.AsNoTracking().OrderBy(c => c.Name);

        var totalCount = await baseQuery.CountAsync(cancellationToken);

        var cities = await baseQuery
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<CityDto>
        {
            Items = cities.Select(CityDto.FromEntity).ToList(),
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount
        };
    }
}
