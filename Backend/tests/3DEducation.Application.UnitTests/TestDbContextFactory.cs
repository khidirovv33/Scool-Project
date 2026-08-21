using Microsoft.EntityFrameworkCore;
using _3DEducation.Domain.Constants;
using _3DEducation.Domain.Entities;
using _3DEducation.Infrastructure.Persistence;

namespace _3DEducation.Application.UnitTests;

public static class TestDbContextFactory
{
    public static AppDbContext Create()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new AppDbContext(options);
    }

    public static async Task<(Role Admin, Role Teacher, Role Student)> SeedRolesAsync(AppDbContext context)
    {
        var admin = new Role { Name = RoleNames.Admin };
        var teacher = new Role { Name = RoleNames.Teacher };
        var student = new Role { Name = RoleNames.Student };

        context.Roles.AddRange(admin, teacher, student);
        await context.SaveChangesAsync();

        return (admin, teacher, student);
    }

    public static async Task<Continent> SeedContinentAsync(AppDbContext context, string name = "Asia")
    {
        var continent = new Continent { Name = name };
        context.Continents.Add(continent);
        await context.SaveChangesAsync();
        return continent;
    }
}
