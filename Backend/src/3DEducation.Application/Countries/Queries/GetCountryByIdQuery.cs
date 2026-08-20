using Microsoft.EntityFrameworkCore;
using _3DEducation.Application.Common.Interfaces;
using _3DEducation.Application.Countries.DTOs;

namespace _3DEducation.Application.Countries.Queries;

public record GetCountryByIdQuery(int Id);

public class GetCountryByIdQueryHandler
{
    private readonly IAppDbContext _context;

    public GetCountryByIdQueryHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<CountryDto?> Handle(GetCountryByIdQuery query, CancellationToken cancellationToken = default)
    {
        var country = await _context.Countries
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == query.Id, cancellationToken);

        return country is null ? null : CountryDto.FromEntity(country);
    }
}
