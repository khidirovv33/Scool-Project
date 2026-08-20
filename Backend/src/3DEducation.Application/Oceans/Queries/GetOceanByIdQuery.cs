using Microsoft.EntityFrameworkCore;
using _3DEducation.Application.Common.Interfaces;
using _3DEducation.Application.Oceans.DTOs;

namespace _3DEducation.Application.Oceans.Queries;

public record GetOceanByIdQuery(int Id);

public class GetOceanByIdQueryHandler
{
    private readonly IAppDbContext _context;

    public GetOceanByIdQueryHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<OceanDto?> Handle(GetOceanByIdQuery query, CancellationToken cancellationToken = default)
    {
        var ocean = await _context.Oceans.AsNoTracking().FirstOrDefaultAsync(o => o.Id == query.Id, cancellationToken);
        return ocean is null ? null : OceanDto.FromEntity(ocean);
    }
}
