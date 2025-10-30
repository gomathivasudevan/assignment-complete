using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TaskManagementApi.Features.Tasks;
using TaskManagementApi.Features.Tasks.Models;
using TaskManagementApi.Shared.Database;
using Xunit;

namespace TaskManagementApi.Tests.Repositories;

public class TaskRepositoryTests
{
    [Fact]
    public async Task GetTasksAsync_FiltersAndSortsCorrectly()
    {
        // Arrange
        var options = new DbContextOptionsBuilder<TaskManagementContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        await using var context = new TaskManagementContext(options);
        var repository = new TaskRepository(context);
        var now = DateTime.UtcNow;

        context.Tasks.AddRange(
            new TaskItem
            {
                Id = Guid.NewGuid(),
                Title = "Old Completed",
                Status = TaskItemStatus.Completed,
                Priority = TaskPriority.High,
                DueDate = now.AddDays(1),
                CreatedAt = now.AddDays(-5),
                UpdatedAt = now.AddDays(-5),
                Tags = new List<string> { "ops" }
            },
            new TaskItem
            {
                Id = Guid.NewGuid(),
                Title = "Pending",
                Status = TaskItemStatus.Pending,
                Priority = TaskPriority.Low,
                DueDate = now.AddDays(5),
                CreatedAt = now.AddDays(-3),
                UpdatedAt = now.AddDays(-3),
                Tags = new List<string> { "dev" }
            },
            new TaskItem
            {
                Id = Guid.NewGuid(),
                Title = "New Completed",
                Status = TaskItemStatus.Completed,
                Priority = TaskPriority.High,
                DueDate = now,
                CreatedAt = now.AddDays(-1),
                UpdatedAt = now.AddDays(-1),
                Tags = new List<string> { "ops" }
            }
        );

        await context.SaveChangesAsync();

        // Act
        var (items, total) = await repository.GetTasksAsync(
            pageNumber: 1,
            pageSize: 10,
            status: TaskItemStatus.Completed,
            priority: TaskPriority.High,
            sortBy: "due",
            ascending: true
        );

        // Assert
        Assert.Equal(2, total);
        Assert.Collection(
            items,
            first =>
            {
                Assert.Equal("New Completed", first.Title);
                Assert.Equal(now, first.DueDate);
            },
            second =>
            {
                Assert.Equal("Old Completed", second.Title);
                Assert.Equal(now.AddDays(1), second.DueDate);
            }
        );
    }

    [Fact(Skip = "TODO: Implement TaskRepository.DeleteTaskAsync to enable this test.")]
    public async Task DeleteTaskAsync_RemovesExistingEntity()
    {
        // Arrange
        var options = new DbContextOptionsBuilder<TaskManagementContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        await using var context = new TaskManagementContext(options);
        var repository = new TaskRepository(context);

        var task = new TaskItem
        {
            Id = Guid.NewGuid(),
            Title = "To Delete",
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        context.Tasks.Add(task);
        await context.SaveChangesAsync();

        // Act
        var deleted = await repository.DeleteTaskAsync(task.Id);

        // Assert
        Assert.True(deleted);
        Assert.Empty(context.Tasks);
    }
}
