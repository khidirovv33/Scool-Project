using Microsoft.EntityFrameworkCore;
using _3DEducation.Application.Common.Interfaces;
using _3DEducation.Application.Lakes.DTOs;

namespace _3DEducation.Application.Lakes.Queries;

public record GetLakesQuery;

public class GetLakesQueryHandler
{
    private readonly IAppDbContext _context;

    public GetLakesQueryHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<List<LakeDto>> Handle(GetLakesQuery query, CancellationToken cancellationToken = default)
    {
        var lakes = await _context.Lakes.AsNoTracking().OrderBy(l => l.Name).ToListAsync(cancellationToken);
        return lakes.Select(LakeDto.FromEntity).ToList();
    }
}
