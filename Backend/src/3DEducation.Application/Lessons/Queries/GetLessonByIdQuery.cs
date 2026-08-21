using Microsoft.EntityFrameworkCore;
using _3DEducation.Application.Common.Interfaces;
using _3DEducation.Application.Lessons.DTOs;

namespace _3DEducation.Application.Lessons.Queries;

public record GetLessonByIdQuery(int Id);

public class GetLessonByIdQueryHandler
{
    private readonly IAppDbContext _context;

    public GetLessonByIdQueryHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<LessonDto?> Handle(GetLessonByIdQuery query, CancellationToken cancellationToken = default)
    {
        var lesson = await _context.Lessons
            .Include(l => l.Steps)
            .AsNoTracking()
            .FirstOrDefaultAsync(l => l.Id == query.Id, cancellationToken);

        return lesson is null ? null : LessonDto.FromEntity(lesson);
    }
}
