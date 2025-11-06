using System.Net.Http.Json;
using System.Net.Http.Headers;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using TaskManagementApi.Features.Tasks.DTOs;
using TaskManagementApi.Shared.DTOs;
using Xunit;

namespace TaskManagementApi.Tests.Integration;

public class TaskApiIntegrationTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;

    public TaskApiIntegrationTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task GetTasks_ReturnsSeededData()
    {
        var client = _factory
            .WithWebHostBuilder(builder => builder.UseEnvironment("Development"))
            .CreateClient();

        var loginResponse = await client.PostAsJsonAsync("/api/tasks/login", new
        {
            username = "testuser",
            password = "testpass"
        });

        loginResponse.EnsureSuccessStatusCode();

        var tokenResponse = await loginResponse.Content.ReadFromJsonAsync<TokenResponse>();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", tokenResponse.Token);

        var result = await client.GetFromJsonAsync<PagedResponse<TaskResponseDto>>("/api/tasks");

        Assert.NotNull(result);
        Assert.True(result!.TotalRecords >= 2);
        Assert.NotEmpty(result.Data);
    }
}
