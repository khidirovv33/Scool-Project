using Xunit;

namespace _3DEducation.API.IntegrationTests.Search;

public class SearchTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;

    public SearchTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Search_ByMountainName_FindsPamir()
    {
        var client = _factory.CreateClient();

        var response = await client.GetAsync("/api/search?q=pamir");
        response.EnsureSuccessStatusCode();

        var body = await response.Content.ReadAsStringAsync();
        Assert.Contains("Pamir", body);
        Assert.Contains("Mountain", body);
    }

    [Fact]
    public async Task Search_NoMatch_ReturnsEmptyArray()
    {
        var client = _factory.CreateClient();

        var response = await client.GetAsync("/api/search?q=zzz-nonexistent-zzz");
        response.EnsureSuccessStatusCode();

        var body = await response.Content.ReadAsStringAsync();
        Assert.Equal("[]", body);
    }
}
