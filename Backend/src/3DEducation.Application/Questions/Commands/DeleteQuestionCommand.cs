using Microsoft.EntityFrameworkCore;
using _3DEducation.Application.Common.Interfaces;
using ForbiddenAccessException = _3DEducation.Application.Common.Exceptions.ForbiddenAccessException;

namespace _3DEducation.Application.Questions.Commands;

public record DeleteQuestionCommand(int Id);

public class DeleteQuestionCommandHandler
{
    private readonly IAppDbContext _context;
    private readonly ICurrentUserService _currentUser;

    public DeleteQuestionCommandHandler(IAppDbContext context, ICurrentUserService currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }

    public async Task<bool> Handle(DeleteQuestionCommand command, CancellationToken cancellationToken = default)
    {
        var question = await _context.Questions
            .Include(q => q.LessonStep)
            .ThenInclude(s => s.Lesson)
            .FirstOrDefaultAsync(q => q.Id == command.Id, cancellationToken);

        if (question is null)
        {
            return false;
        }

        if (question.LessonStep.Lesson.TeacherId != _currentUser.UserId)
        {
            throw new ForbiddenAccessException("Вы можете изменять только свои уроки");
        }

        _context.Questions.Remove(question);
        await _context.SaveChangesAsync(cancellationToken);

        return true;
    }
}
