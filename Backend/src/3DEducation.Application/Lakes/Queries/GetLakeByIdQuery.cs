using Microsoft.EntityFrameworkCore;
using _3DEducation.Application.Common.Interfaces;
using _3DEducation.Application.Lakes.DTOs;

namespace _3DEducation.Application.Lakes.Queries;

public record GetLakeByIdQuery(int Id);

public class GetLakeByIdQueryHandler
{
    private readonly IAppDbContext _context;

    public GetLakeByIdQueryHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<LakeDto?> Handle(GetLakeByIdQuery query, CancellationToken cancellationToken = default)
    {
        var lake = await _context.Lakes.AsNoTracking().FirstOrDefaultAsync(l => l.Id == query.Id, cancellationToken);
        return lake is null ? null : LakeDto.FromEntity(lake);
    }
}
