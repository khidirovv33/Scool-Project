using Microsoft.EntityFrameworkCore;
using _3DEducation.Application.Common.Interfaces;
using ForbiddenAccessException = _3DEducation.Application.Common.Exceptions.ForbiddenAccessException;

namespace _3DEducation.Application.Lessons.Commands;

public record DeleteLessonCommand(int Id);

public class DeleteLessonCommandHandler
{
    private readonly IAppDbContext _context;
    private readonly ICurrentUserService _currentUser;

    public DeleteLessonCommandHandler(IAppDbContext context, ICurrentUserService currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }

    public async Task<bool> Handle(DeleteLessonCommand command, CancellationToken cancellationToken = default)
    {
        var lesson = await _context.Lessons.FirstOrDefaultAsync(l => l.Id == command.Id, cancellationToken);

        if (lesson is null)
        {
            return false;
        }

        if (lesson.TeacherId != _currentUser.UserId)
        {
            throw new ForbiddenAccessException("Вы можете удалять только свои уроки");
        }

        _context.Lessons.Remove(lesson);
        await _context.SaveChangesAsync(cancellationToken);

        return true;
    }
}
