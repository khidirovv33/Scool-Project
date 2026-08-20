using Microsoft.EntityFrameworkCore;
using _3DEducation.Application.Common.Interfaces;
using _3DEducation.Application.Rivers.DTOs;

namespace _3DEducation.Application.Rivers.Queries;

public record GetRiverByIdQuery(int Id);

public class GetRiverByIdQueryHandler
{
    private readonly IAppDbContext _context;

    public GetRiverByIdQueryHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<RiverDto?> Handle(GetRiverByIdQuery query, CancellationToken cancellationToken = default)
    {
        var river = await _context.Rivers
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.Id == query.Id, cancellationToken);

        return river is null ? null : RiverDto.FromEntity(river);
    }
}
