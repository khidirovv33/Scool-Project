using Microsoft.EntityFrameworkCore;
using _3DEducation.Application.Common.Interfaces;
using ForbiddenAccessException = _3DEducation.Application.Common.Exceptions.ForbiddenAccessException;

namespace _3DEducation.Application.Lessons.Commands;

public record DeleteLessonStepCommand(int Id);

public class DeleteLessonStepCommandHandler
{
    private readonly IAppDbContext _context;
    private readonly ICurrentUserService _currentUser;

    public DeleteLessonStepCommandHandler(IAppDbContext context, ICurrentUserService currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }

    public async Task<bool> Handle(DeleteLessonStepCommand command, CancellationToken cancellationToken = default)
    {
        var step = await _context.LessonSteps
            .Include(s => s.Lesson)
            .FirstOrDefaultAsync(s => s.Id == command.Id, cancellationToken);

        if (step is null)
        {
            return false;
        }

        if (step.Lesson.TeacherId != _currentUser.UserId)
        {
            throw new ForbiddenAccessException("Вы можете изменять только свои уроки");
        }

        _context.LessonSteps.Remove(step);
        await _context.SaveChangesAsync(cancellationToken);

        return true;
    }
}
