using System.Net.Http.Headers;
using System.Net.Http.Json;
using _3DEducation.API.Controllers;
using _3DEducation.Application.Auth.DTOs;

namespace _3DEducation.API.IntegrationTests;

public static class TestAuthHelper
{
    public static async Task<string> LoginAsync(HttpClient client, string email, string password)
    {
        var response = await client.PostAsJsonAsync("/api/auth/login", new LoginRequest(email, password));
        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<AuthResultDto>();
        return result!.AccessToken;
    }

    public static async Task AuthenticateAsAdminAsync(HttpClient client)
    {
        var token = await LoginAsync(client, "admin@example.com", "Password123!");
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
    }

    public static async Task AuthenticateAsTeacherAsync(HttpClient client)
    {
        var token = await LoginAsync(client, "teacher@example.com", "Password123!");
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
    }

    public static async Task<string> RegisterAndLoginTeacherAsync(HttpClient client, string firstName = "New")
    {
        var email = $"{firstName.ToLower()}{Guid.NewGuid()}@example.com";
        await client.PostAsJsonAsync("/api/auth/register", new RegisterRequest(firstName, "Teacher", email, "Password123!"));
        return await LoginAsync(client, email, "Password123!");
    }
}
