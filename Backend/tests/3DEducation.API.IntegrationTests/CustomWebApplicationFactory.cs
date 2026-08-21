using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using _3DEducation.Application.Common.Interfaces;
using _3DEducation.Infrastructure.Persistence;
using _3DEducation.Infrastructure.Persistence.Seed;

namespace _3DEducation.API.IntegrationTests;

public class CustomWebApplicationFactory : WebApplicationFactory<Program>
{
    private readonly string _databaseName = Guid.NewGuid().ToString();

    public CustomWebApplicationFactory()
    {
        // Program.cs reads Jwt:SecretKey eagerly (outside any IOptionsMonitor) while wiring up
        // JwtBearer, before WebApplicationFactory's ConfigureAppConfiguration hook gets a chance
        // to run. User secrets (the real key) only auto-load for Development, and this factory
        // runs under "Testing" — so the value has to land via an env var, which the config
        // pipeline picks up right at WebApplication.CreateBuilder(), ahead of that early read.
        Environment.SetEnvironmentVariable("Jwt__SecretKey", "integration-test-signing-key-at-least-32-bytes-long!");
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");

        builder.ConfigureServices(services =>
        {
            // AddDbContext registers DbContextOptions<AppDbContext> plus internal generic
            // "configuration applier" descriptors that also close over AppDbContext — all of them
            // must go, or the Npgsql provider stays wired alongside InMemory and EF throws.
            var descriptorsToRemove = services
                .Where(d => d.ServiceType == typeof(AppDbContext)
                    || (d.ServiceType.IsGenericType && d.ServiceType.GenericTypeArguments.Contains(typeof(AppDbContext))))
                .ToList();

            foreach (var descriptor in descriptorsToRemove)
            {
                services.Remove(descriptor);
            }

            services.AddDbContext<AppDbContext>(options => options.UseInMemoryDatabase(_databaseName));

            using var scope = services.BuildServiceProvider().CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var passwordHasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher>();

            context.Database.EnsureCreated();
            DbInitializer.SeedAsync(context, passwordHasher).GetAwaiter().GetResult();
        });
    }
}
