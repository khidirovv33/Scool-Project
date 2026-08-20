using Microsoft.EntityFrameworkCore;
using _3DEducation.Application.Common.Interfaces;
using _3DEducation.Application.Mountains.DTOs;

namespace _3DEducation.Application.Mountains.Queries;

public record GetMountainByIdQuery(int Id);

public class GetMountainByIdQueryHandler
{
    private readonly IAppDbContext _context;

    public GetMountainByIdQueryHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<MountainDto?> Handle(GetMountainByIdQuery query, CancellationToken cancellationToken = default)
    {
        var mountain = await _context.Mountains
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.Id == query.Id, cancellationToken);

        return mountain is null ? null : MountainDto.FromEntity(mountain);
    }
}
