using System.Net.Http.Json;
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

        var result = await client.GetFromJsonAsync<PagedResponse<TaskResponseDto>>("/api/tasks");

        Assert.NotNull(result);
        Assert.True(result!.TotalRecords >= 2);
        Assert.NotEmpty(result.Data);
    }
}
