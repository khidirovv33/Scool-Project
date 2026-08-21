using Microsoft.EntityFrameworkCore;
using _3DEducation.Application.Common.Interfaces;
using _3DEducation.Application.Questions.DTOs;

namespace _3DEducation.Application.Questions.Queries;

public record GetLessonStepQuestionsQuery(int LessonStepId);

public class GetLessonStepQuestionsQueryHandler
{
    private readonly IAppDbContext _context;

    public GetLessonStepQuestionsQueryHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<List<QuestionDto>> Handle(GetLessonStepQuestionsQuery query, CancellationToken cancellationToken = default)
    {
        var questions = await _context.Questions
            .Include(q => q.Answers)
            .AsNoTracking()
            .Where(q => q.LessonStepId == query.LessonStepId)
            .ToListAsync(cancellationToken);

        return questions.Select(QuestionDto.FromEntity).ToList();
    }
}
