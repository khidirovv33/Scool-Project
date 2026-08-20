using Microsoft.EntityFrameworkCore;
using _3DEducation.Application.Common.Interfaces;
using _3DEducation.Application.Seas.DTOs;

namespace _3DEducation.Application.Seas.Queries;

public record GetSeaByIdQuery(int Id);

public class GetSeaByIdQueryHandler
{
    private readonly IAppDbContext _context;

    public GetSeaByIdQueryHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<SeaDto?> Handle(GetSeaByIdQuery query, CancellationToken cancellationToken = default)
    {
        var sea = await _context.Seas.AsNoTracking().FirstOrDefaultAsync(s => s.Id == query.Id, cancellationToken);
        return sea is null ? null : SeaDto.FromEntity(sea);
    }
}
