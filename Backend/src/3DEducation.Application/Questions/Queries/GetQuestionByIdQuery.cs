using Microsoft.EntityFrameworkCore;
using _3DEducation.Application.Common.Interfaces;
using _3DEducation.Application.Questions.DTOs;

namespace _3DEducation.Application.Questions.Queries;

public record GetQuestionByIdQuery(int Id);

public class GetQuestionByIdQueryHandler
{
    private readonly IAppDbContext _context;

    public GetQuestionByIdQueryHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<QuestionDto?> Handle(GetQuestionByIdQuery query, CancellationToken cancellationToken = default)
    {
        var question = await _context.Questions
            .Include(q => q.Answers)
            .AsNoTracking()
            .FirstOrDefaultAsync(q => q.Id == query.Id, cancellationToken);

        return question is null ? null : QuestionDto.FromEntity(question);
    }
}
