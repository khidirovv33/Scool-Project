using Microsoft.EntityFrameworkCore;
using _3DEducation.Domain.Entities;

namespace _3DEducation.Application.Common.Interfaces;

public interface IAppDbContext
{
    DbSet<Continent> Continents { get; }
    DbSet<Country> Countries { get; }
    DbSet<City> Cities { get; }
    DbSet<Mountain> Mountains { get; }
    DbSet<River> Rivers { get; }
    DbSet<Lake> Lakes { get; }
    DbSet<Ocean> Oceans { get; }
    DbSet<Sea> Seas { get; }
    DbSet<Role> Roles { get; }
    DbSet<User> Users { get; }
    DbSet<RefreshToken> RefreshTokens { get; }
    DbSet<Lesson> Lessons { get; }
    DbSet<LessonStep> LessonSteps { get; }
    DbSet<Question> Questions { get; }
    DbSet<Answer> Answers { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
