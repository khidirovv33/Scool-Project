using Microsoft.EntityFrameworkCore;
using _3DEducation.Application.Common.Interfaces;
using _3DEducation.Application.Lessons.DTOs;

namespace _3DEducation.Application.Lessons.Queries;

public record GetLessonsQuery;

public class GetLessonsQueryHandler
{
    private readonly IAppDbContext _context;

    public GetLessonsQueryHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<List<LessonDto>> Handle(GetLessonsQuery query, CancellationToken cancellationToken = default)
    {
        var lessons = await _context.Lessons
            .AsNoTracking()
            .OrderByDescending(l => l.CreatedAt)
            .ToListAsync(cancellationToken);

        return lessons.Select(LessonDto.Summary).ToList();
    }
}
