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

    [Fact]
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

    [Fact]
    public async Task UpdateTaskAsync_UpdateExistingEntity()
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
            Title = "Original Title",
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        context.Tasks.Add(task);
        await context.SaveChangesAsync();

        //updating the task
        task.Title = "Updated Title";
        task.UpdatedAt = DateTime.UtcNow;

        // Act
        var updated = await repository.UpdateTaskAsync(task);

        // Assert
        Assert.NotNull(updated);
        Assert.Equal("Updated Title", updated.Title);
    }

    [Fact]
    public async Task GetTaskByIdAsync_AddEntity()
    {
        // Arrange
        var options = new DbContextOptionsBuilder<TaskManagementContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        await using var context = new TaskManagementContext(options);
        var repository = new TaskRepository(context);
        var now = DateTime.UtcNow;

        var task = new TaskItem
        {
            Id = Guid.NewGuid(),
            Title = "Adding new Entity",
            Status = TaskItemStatus.InProgress,
            Priority = TaskPriority.High,
            DueDate = now.AddDays(1),
            CreatedAt = now,
            UpdatedAt = now,
            Tags = new List<string> { "new" }
        };

        //Act
        var result = await repository.CreateTaskAsync(task);

        //Assert
        Assert.NotNull(result);
        Assert.Equal(task.Id, result.Id);
        Assert.Equal("Adding new Entity", result?.Title);
    }

    [Fact]
    public async Task GetTaskByIdAsync_GetSpecificEntity()
    {
        // Arrange
        var options = new DbContextOptionsBuilder<TaskManagementContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        await using var context = new TaskManagementContext(options);
        var repository = new TaskRepository(context);
        var now = DateTime.UtcNow;

        var task = new TaskItem
        {
            Id = Guid.NewGuid(),
            Title = "Get By Id",
            Status = TaskItemStatus.InProgress,
            Priority = TaskPriority.High,
            DueDate = now.AddDays(1),
            CreatedAt = now.AddDays(-5),
            UpdatedAt = now.AddDays(-5),
            Tags = new List<string> { "new" }
        };

        context.Tasks.Add(task);
        await context.SaveChangesAsync();

        //Act
        var result = await repository.GetTaskByIdAsync(task.Id);

        //Assert
        Assert.NotNull(result);
        Assert.Equal(task.Id, result.Id);
        Assert.Equal("Get By Id", result.Title);
    }
}
