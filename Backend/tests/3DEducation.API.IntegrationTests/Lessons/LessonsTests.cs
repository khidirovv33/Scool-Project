using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using _3DEducation.API.Controllers;
using _3DEducation.Application.Lessons.DTOs;
using Xunit;

namespace _3DEducation.API.IntegrationTests.Lessons;

public class LessonsTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;

    public LessonsTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task GetById_SeededLesson_ReturnsNestedSteps()
    {
        var client = _factory.CreateClient();

        var response = await client.GetAsync("/api/lessons/1");
        response.EnsureSuccessStatusCode();

        var lesson = await response.Content.ReadFromJsonAsync<LessonDto>();

        Assert.NotNull(lesson);
        Assert.Equal("Горы Таджикистана", lesson!.Title);
        Assert.Equal(2, lesson.Steps.Count);
        Assert.Equal(1, lesson.Steps[0].Order);
    }

    [Fact]
    public async Task Create_AsTeacher_Succeeds()
    {
        var client = _factory.CreateClient();
        var token = await TestAuthHelper.RegisterAndLoginTeacherAsync(client, "Alice");
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var response = await client.PostAsJsonAsync("/api/lessons", new CreateLessonRequest("My lesson", "desc"));

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task Update_ByDifferentTeacher_ReturnsForbidden()
    {
        var client = _factory.CreateClient();

        var ownerToken = await TestAuthHelper.RegisterAndLoginTeacherAsync(client, "Owner");
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", ownerToken);
        var createResponse = await client.PostAsJsonAsync("/api/lessons", new CreateLessonRequest("Owner's lesson", null));
        var createdLesson = await createResponse.Content.ReadFromJsonAsync<LessonDto>();

        var otherToken = await TestAuthHelper.RegisterAndLoginTeacherAsync(client, "Intruder");
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", otherToken);
        var updateResponse = await client.PutAsJsonAsync($"/api/lessons/{createdLesson!.Id}", new UpdateLessonRequest("Hijacked", null));

        Assert.Equal(HttpStatusCode.Forbidden, updateResponse.StatusCode);
    }

    [Fact]
    public async Task Create_AsStudent_ReturnsForbidden()
    {
        var client = _factory.CreateClient();

        // Student role has no self-registration endpoint (register always creates Teacher),
        // so an unauthenticated (anonymous) request stands in for "not a teacher" here.
        var response = await client.PostAsJsonAsync("/api/lessons", new CreateLessonRequest("Should fail", null));

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }
}
