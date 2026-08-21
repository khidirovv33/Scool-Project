using System.Net;
using System.Net.Http.Json;
using _3DEducation.API.Controllers;
using _3DEducation.Application.Auth.DTOs;
using Xunit;

namespace _3DEducation.API.IntegrationTests.Auth;

public class AuthTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;

    public AuthTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Register_NewEmail_ReturnsOk()
    {
        var request = new RegisterRequest("Jane", "Smith", $"jane{Guid.NewGuid()}@example.com", "Password123!");

        var response = await _client.PostAsJsonAsync("/api/auth/register", request);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Register_DuplicateEmail_ReturnsUnprocessableEntity()
    {
        var email = $"dup{Guid.NewGuid()}@example.com";
        var request = new RegisterRequest("Jane", "Smith", email, "Password123!");

        await _client.PostAsJsonAsync("/api/auth/register", request);
        var response = await _client.PostAsJsonAsync("/api/auth/register", request);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
    }

    [Fact]
    public async Task Login_SeededTeacher_ReturnsTokens()
    {
        var request = new LoginRequest("teacher@example.com", "Password123!");

        var response = await _client.PostAsJsonAsync("/api/auth/login", request);
        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<AuthResultDto>();

        Assert.NotNull(result);
        Assert.False(string.IsNullOrEmpty(result!.AccessToken));
        Assert.False(string.IsNullOrEmpty(result.RefreshToken));
    }

    [Fact]
    public async Task Login_WrongPassword_ReturnsUnauthorized()
    {
        var request = new LoginRequest("teacher@example.com", "WrongPassword1!");

        var response = await _client.PostAsJsonAsync("/api/auth/login", request);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Refresh_ValidToken_RotatesAndInvalidatesOldToken()
    {
        var login = await _client.PostAsJsonAsync("/api/auth/login", new LoginRequest("teacher@example.com", "Password123!"));
        var loginResult = await login.Content.ReadFromJsonAsync<AuthResultDto>();

        var refreshResponse = await _client.PostAsJsonAsync("/api/auth/refresh", new RefreshRequest(loginResult!.RefreshToken));
        refreshResponse.EnsureSuccessStatusCode();

        var refreshResult = await refreshResponse.Content.ReadFromJsonAsync<AuthResultDto>();
        Assert.NotEqual(loginResult.RefreshToken, refreshResult!.RefreshToken);

        // Old refresh token must now be revoked
        var reuseResponse = await _client.PostAsJsonAsync("/api/auth/refresh", new RefreshRequest(loginResult.RefreshToken));
        Assert.Equal(HttpStatusCode.Unauthorized, reuseResponse.StatusCode);
    }
}
