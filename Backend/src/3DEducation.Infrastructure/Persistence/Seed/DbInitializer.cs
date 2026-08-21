using Microsoft.EntityFrameworkCore;
using _3DEducation.Application.Common.Interfaces;
using _3DEducation.Domain.Constants;
using _3DEducation.Domain.Entities;
using _3DEducation.Domain.Enums;

namespace _3DEducation.Infrastructure.Persistence.Seed;

/// <summary>Тестовые данные для разработки (раздел 81 ТЗ). Не использовать в реальном продукте без проверки.</summary>
public static class DbInitializer
{
    public static async Task SeedAsync(AppDbContext context, IPasswordHasher passwordHasher, CancellationToken cancellationToken = default)
    {
        if (!await context.Roles.AnyAsync(cancellationToken))
        {
            context.Roles.AddRange(
                new Role { Name = RoleNames.Admin },
                new Role { Name = RoleNames.Teacher },
                new Role { Name = RoleNames.Student });

            await context.SaveChangesAsync(cancellationToken);
        }

        if (await context.Continents.AnyAsync(cancellationToken))
        {
            return;
        }

        var asia = new Continent { Name = "Asia", Description = "Крупнейший континент Земли" };

        var tajikistan = new Country
        {
            Name = "Tajikistan", Code = "TJ", Capital = "Dushanbe",
            Area = 143100, Population = 9_750_000,
            Latitude = 38.861, Longitude = 71.276,
            Description = "Горная страна в Центральной Азии", Continent = asia
        };
        var uzbekistan = new Country
        {
            Name = "Uzbekistan", Code = "UZ", Capital = "Tashkent",
            Area = 447_400, Population = 34_900_000,
            Latitude = 41.377, Longitude = 64.585,
            Description = "Страна в Центральной Азии", Continent = asia
        };
        var kazakhstan = new Country
        {
            Name = "Kazakhstan", Code = "KZ", Capital = "Astana",
            Area = 2_724_900, Population = 19_600_000,
            Latitude = 48.0196, Longitude = 66.9237,
            Description = "Крупнейшая страна Центральной Азии", Continent = asia
        };
        var kyrgyzstan = new Country
        {
            Name = "Kyrgyzstan", Code = "KG", Capital = "Bishkek",
            Area = 199_951, Population = 6_700_000,
            Latitude = 41.20438, Longitude = 74.766098,
            Description = "Горная страна в Центральной Азии", Continent = asia
        };
        var afghanistan = new Country
        {
            Name = "Afghanistan", Code = "AF", Capital = "Kabul",
            Area = 652_860, Population = 40_000_000,
            Latitude = 33.93911, Longitude = 67.709953,
            Description = "Страна в Южной и Центральной Азии", Continent = asia
        };
        var china = new Country
        {
            Name = "China", Code = "CN", Capital = "Beijing",
            Area = 9_596_961, Population = 1_412_000_000,
            Latitude = 35.86166, Longitude = 104.195397,
            Description = "Крупнейшая страна Восточной Азии", Continent = asia
        };

        context.Continents.Add(asia);
        context.Countries.AddRange(tajikistan, uzbekistan, kazakhstan, kyrgyzstan, afghanistan, china);

        context.Cities.AddRange(
            new City { Name = "Dushanbe", Country = tajikistan, Population = 863_400, Latitude = 38.5598, Longitude = 68.7870 },
            new City { Name = "Tashkent", Country = uzbekistan, Population = 2_500_000, Latitude = 41.2995, Longitude = 69.2401 },
            new City { Name = "Almaty", Country = kazakhstan, Population = 2_000_000, Latitude = 43.2220, Longitude = 76.8512 },
            new City { Name = "Bishkek", Country = kyrgyzstan, Population = 1_074_000, Latitude = 42.8746, Longitude = 74.5698 },
            new City { Name = "Kabul", Country = afghanistan, Population = 4_600_000, Latitude = 34.5553, Longitude = 69.2075 });

        var pamir = new Mountain { Name = "Pamir", Country = tajikistan, Height = 7495, Latitude = 38.5, Longitude = 73.0, Description = "«Крыша мира» — горная система, включающая пик Исмоила Сомони" };
        context.Mountains.AddRange(
            pamir,
            new Mountain { Name = "Hissar Range", Country = tajikistan, Height = 4643, Latitude = 38.8, Longitude = 68.5, Description = "Хребет Памиро-Алая к северу от Душанбе" });

        var adminRole = await context.Roles.FirstAsync(r => r.Name == RoleNames.Admin, cancellationToken);
        var teacherRole = await context.Roles.FirstAsync(r => r.Name == RoleNames.Teacher, cancellationToken);
        var now = DateTime.UtcNow;

        var demoAdmin = new User
        {
            FirstName = "Demo", LastName = "Admin", Email = "admin@example.com",
            PasswordHash = passwordHasher.Hash("Password123!"),
            Role = adminRole, RoleId = adminRole.Id,
            CreatedAt = now, UpdatedAt = now
        };
        var demoTeacher = new User
        {
            FirstName = "Demo", LastName = "Teacher", Email = "teacher@example.com",
            PasswordHash = passwordHasher.Hash("Password123!"),
            Role = teacherRole, RoleId = teacherRole.Id,
            CreatedAt = now, UpdatedAt = now
        };
        context.Users.AddRange(demoAdmin, demoTeacher);

        await context.SaveChangesAsync(cancellationToken);

        var lesson = new Lesson
        {
            Title = "Горы Таджикистана",
            Description = "Изучение основных горных систем",
            Teacher = demoTeacher,
            CreatedAt = now,
            UpdatedAt = now,
            Steps =
            {
                new LessonStep
                {
                    Order = 1, Title = "Таджикистан", Description = "Рассмотрим территорию страны",
                    Latitude = tajikistan.Latitude, Longitude = tajikistan.Longitude, Zoom = 5,
                    ObjectId = tajikistan.Id, ObjectType = GeoObjectType.Country, Duration = 30
                },
                new LessonStep
                {
                    Order = 2, Title = "Памир", Description = "Изучим Памир",
                    Latitude = pamir.Latitude, Longitude = pamir.Longitude, Zoom = 8,
                    ObjectId = pamir.Id, ObjectType = GeoObjectType.Mountain, Duration = 45
                }
            }
        };

        context.Lessons.Add(lesson);
        await context.SaveChangesAsync(cancellationToken);
    }
}
