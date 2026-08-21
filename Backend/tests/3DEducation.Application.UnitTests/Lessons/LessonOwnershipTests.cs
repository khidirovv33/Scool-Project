using _3DEducation.Application.Common.Exceptions;
using _3DEducation.Application.Lessons.Commands;
using _3DEducation.Application.Lessons.Validators;
using _3DEducation.Domain.Entities;
using Xunit;

namespace _3DEducation.Application.UnitTests.Lessons;

public class LessonOwnershipTests
{
    private static async Task<(_3DEducation.Infrastructure.Persistence.AppDbContext Context, Lesson Lesson, int OwnerId)> SeedLessonAsync()
    {
        var context = TestDbContextFactory.Create();
        var (_, teacher, _) = await TestDbContextFactory.SeedRolesAsync(context);

        var owner = new User
        {
            FirstName = "Owner", LastName = "Teacher", Email = "owner@example.com",
            PasswordHash = "hash", Role = teacher, RoleId = teacher.Id,
            CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow
        };
        context.Users.Add(owner);
        await context.SaveChangesAsync();

        var lesson = new Lesson
        {
            Title = "Original title",
            Teacher = owner,
            TeacherId = owner.Id,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
        context.Lessons.Add(lesson);
        await context.SaveChangesAsync();

        return (context, lesson, owner.Id);
    }

    [Fact]
    public async Task Update_ByOwner_Succeeds()
    {
        var (context, lesson, ownerId) = await SeedLessonAsync();
        var currentUser = new FakeCurrentUserService(ownerId, "Teacher");
        var handler = new UpdateLessonCommandHandler(context, currentUser, new UpdateLessonCommandValidator());

        var result = await handler.Handle(new UpdateLessonCommand(lesson.Id, "New title", null));

        Assert.NotNull(result);
        Assert.Equal("New title", result!.Title);
    }

    [Fact]
    public async Task Update_ByOtherTeacher_ThrowsForbidden()
    {
        var (context, lesson, ownerId) = await SeedLessonAsync();
        var otherTeacherId = ownerId + 1;
        var currentUser = new FakeCurrentUserService(otherTeacherId, "Teacher");
        var handler = new UpdateLessonCommandHandler(context, currentUser, new UpdateLessonCommandValidator());

        await Assert.ThrowsAsync<ForbiddenAccessException>(
            () => handler.Handle(new UpdateLessonCommand(lesson.Id, "Hijacked title", null)));
    }

    [Fact]
    public async Task Delete_ByOtherTeacher_ThrowsForbidden()
    {
        var (context, lesson, ownerId) = await SeedLessonAsync();
        var otherTeacherId = ownerId + 1;
        var currentUser = new FakeCurrentUserService(otherTeacherId, "Teacher");
        var handler = new DeleteLessonCommandHandler(context, currentUser);

        await Assert.ThrowsAsync<ForbiddenAccessException>(
            () => handler.Handle(new DeleteLessonCommand(lesson.Id)));
    }

    [Fact]
    public async Task Delete_ByOwner_Succeeds()
    {
        var (context, lesson, ownerId) = await SeedLessonAsync();
        var currentUser = new FakeCurrentUserService(ownerId, "Teacher");
        var handler = new DeleteLessonCommandHandler(context, currentUser);

        var deleted = await handler.Handle(new DeleteLessonCommand(lesson.Id));

        Assert.True(deleted);
    }
}
