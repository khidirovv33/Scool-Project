using _3DEducation.Application.Search.Queries;
using _3DEducation.Domain.Entities;
using Xunit;

namespace _3DEducation.Application.UnitTests.Search;

public class SearchQueryHandlerTests
{
    private static async Task<AppDbContextSeed> SeedAsync()
    {
        var context = TestDbContextFactory.Create();
        var continent = await TestDbContextFactory.SeedContinentAsync(context);

        var tajikistan = new Country
        {
            Name = "Tajikistan", Code = "TJ", Capital = "Dushanbe",
            Area = 143100, Population = 9_750_000, Latitude = 38.861, Longitude = 71.276,
            Continent = continent, ContinentId = continent.Id
        };
        context.Countries.Add(tajikistan);

        context.Cities.Add(new City { Name = "Dushanbe", Country = tajikistan, Population = 863_400, Latitude = 38.5598, Longitude = 68.7870 });
        context.Mountains.Add(new Mountain { Name = "Pamir", Country = tajikistan, Height = 7495, Latitude = 38.5, Longitude = 73.0 });

        await context.SaveChangesAsync();

        return new AppDbContextSeed(context, tajikistan);
    }

    private record AppDbContextSeed(_3DEducation.Infrastructure.Persistence.AppDbContext Context, Country Tajikistan);

    [Fact]
    public async Task Handle_MatchesCountryByPartialNameCaseInsensitive()
    {
        var seed = await SeedAsync();
        var handler = new SearchQueryHandler(seed.Context);

        var results = await handler.Handle(new SearchQuery("tajik"));

        Assert.Contains(results, r => r.Type == "Country" && r.Name == "Tajikistan");
    }

    [Fact]
    public async Task Handle_MatchesAcrossMultipleTypes()
    {
        var seed = await SeedAsync();
        var handler = new SearchQueryHandler(seed.Context);

        var pamirResults = await handler.Handle(new SearchQuery("pamir"));
        var dushanbeResults = await handler.Handle(new SearchQuery("dushanbe"));

        Assert.Contains(pamirResults, r => r.Type == "Mountain");
        // "Dushanbe" matches both the City and the Country's capital field
        Assert.Contains(dushanbeResults, r => r.Type == "City");
        Assert.Contains(dushanbeResults, r => r.Type == "Country");
    }

    [Fact]
    public async Task Handle_NoMatch_ReturnsEmpty()
    {
        var seed = await SeedAsync();
        var handler = new SearchQueryHandler(seed.Context);

        var results = await handler.Handle(new SearchQuery("nonexistent-xyz"));

        Assert.Empty(results);
    }

    [Fact]
    public async Task Handle_EmptyTerm_ReturnsEmpty()
    {
        var seed = await SeedAsync();
        var handler = new SearchQueryHandler(seed.Context);

        var results = await handler.Handle(new SearchQuery(""));

        Assert.Empty(results);
    }
}
