using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using _3DEducation.API.Controllers;
using Xunit;

namespace _3DEducation.API.IntegrationTests.Countries;

public class CountriesTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;

    public CountriesTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task GetAll_ReturnsSeededCountries()
    {
        var client = _factory.CreateClient();

        var response = await client.GetAsync("/api/countries");
        response.EnsureSuccessStatusCode();

        var body = await response.Content.ReadAsStringAsync();
        Assert.Contains("Tajikistan", body);
    }

    [Fact]
    public async Task Create_WithoutAuth_ReturnsUnauthorized()
    {
        var client = _factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/countries", ValidCountryRequest());

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Create_AsTeacher_ReturnsForbidden()
    {
        var client = _factory.CreateClient();
        await TestAuthHelper.AuthenticateAsTeacherAsync(client);

        var response = await client.PostAsJsonAsync("/api/countries", ValidCountryRequest());

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Create_AsAdmin_ReturnsCreated()
    {
        var client = _factory.CreateClient();
        await TestAuthHelper.AuthenticateAsAdminAsync(client);

        var response = await client.PostAsJsonAsync("/api/countries", ValidCountryRequest());

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task Create_AsAdminWithInvalidLatitude_ReturnsUnprocessableEntityWithEnvelope()
    {
        var client = _factory.CreateClient();
        await TestAuthHelper.AuthenticateAsAdminAsync(client);

        var invalidRequest = new CreateCountryRequest("Invalidia", "IV", "Capital", 100, 100, null, 999, 0, 1);
        var response = await client.PostAsJsonAsync("/api/countries", invalidRequest);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);

        var body = await response.Content.ReadAsStringAsync();
        using var json = JsonDocument.Parse(body);
        Assert.False(json.RootElement.GetProperty("success").GetBoolean());
        Assert.True(json.RootElement.GetProperty("errors").GetArrayLength() > 0);
    }

    private static CreateCountryRequest ValidCountryRequest() =>
        new("Testland", $"T{Guid.NewGuid().ToString()[..2].ToUpper()}", "Test City", 1000, 1000, "desc", 10, 10, 1);
}
