using Microsoft.EntityFrameworkCore;
using _3DEducation.Application.Cities.DTOs;
using _3DEducation.Application.Common.Interfaces;

namespace _3DEducation.Application.Cities.Queries;

public record GetCityByIdQuery(int Id);

public class GetCityByIdQueryHandler
{
    private readonly IAppDbContext _context;

    public GetCityByIdQueryHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<CityDto?> Handle(GetCityByIdQuery query, CancellationToken cancellationToken = default)
    {
        var city = await _context.Cities
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == query.Id, cancellationToken);

        return city is null ? null : CityDto.FromEntity(city);
    }
}
