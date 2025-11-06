using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TaskManagementApi.Features.Tasks;
using TaskManagementApi.Features.Tasks.Models;
using Xunit;

namespace TaskManagementApi.Tests.Services;

public class TaskServiceTests
{
    private readonly InMemoryTaskRepository _repository = new();
    private readonly TaskService _sut;

    public TaskServiceTests()
    {
        _sut = new TaskService(_repository);
    }

    [Fact]
    public async Task GetTasksAsync_ReturnsPagedTasks()
    {
        // Arrange
        var now = DateTime.UtcNow;
        _repository.Seed(
            new TaskItem
            {
                Title = "Seeded Task",
                CreatedAt = now.AddDays(-1),
                UpdatedAt = now.AddDays(-1),
                Priority = TaskPriority.High
            }
        );

        // Act
        var (items, total) = await _sut.GetTasksAsync(
            pageNumber: 0,
            pageSize: -5,
            status: null,
            priority: null,
            sortBy: null,
            ascending: true
        );

        // Assert
        Assert.Equal(1, total);
        var task = Assert.Single(items);
        Assert.Equal("Seeded Task", task.Title);
        Assert.Equal(TaskPriority.High, task.Priority);
    }

    [Fact]
    public async Task GetTaskByIdAsync_WhenTaskExists_ReturnsTask()
    {
        // Arrange
        var now = DateTime.UtcNow;
        var task = new TaskItem
        {
            Id = Guid.NewGuid(),
            Title = "Get Task",
            CreatedAt = now.AddDays(-1),
            UpdatedAt = now.AddDays(-1),
            Priority = TaskPriority.High
        };
        _repository.Seed(task);

        // Act
        var result = await _sut.GetTaskByIdAsync(task.Id);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(task.Id, result.Id);
        Assert.Equal("Get Task", result.Title);
    }

    [Fact]
    public async Task CreateTaskAsync_WithPastDueDate_ThrowsArgumentException()
    {
        // Arrange
        var task = new TaskItem { Title = "Past Due", DueDate = DateTime.UtcNow.AddDays(-1) };

        // Act
        var action = () => _sut.CreateTaskAsync(task);

        // Assert
        await Assert.ThrowsAsync<ArgumentException>(action);
    
    }

    [Fact]
    public async Task CreateTaskAsync_ReturnsCreatedTask()
    {
        // Arrange
        var task = new TaskItem { Id = Guid.NewGuid(), Title = "Past Due", DueDate = DateTime.UtcNow};

        // Act
        var result = await _sut.CreateTaskAsync(task);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(task.Id, result.Id);
    }

    [Fact]
    public async Task UpdateTaskAsync_WhenTaskExists_ReturnsUpdatedTask()
    {
        // Arrange
        var original = await _sut.CreateTaskAsync(
            new TaskItem
            {
                Title = "Original",
                Description = "First",
                Priority = TaskPriority.Low,
                Tags = new List<string> { "initial" }
            }
        );

        var updatedModel = new TaskItem
        {
            Title = "Updated",
            Description = "Second",
            Priority = TaskPriority.High,
            Status = TaskItemStatus.InProgress,
            Tags = new List<string> { "refined" }
        };

        // Act
        var updated = await _sut.UpdateTaskAsync(original.Id, updatedModel);

        // Assert
        Assert.NotNull(updated);
        Assert.Equal("Updated", updated!.Title);
        Assert.Equal(TaskItemStatus.InProgress, updated.Status);
        Assert.Equal(TaskPriority.High, updated.Priority);
        Assert.Equal("Second", updated.Description);
        Assert.Contains("refined", updated.Tags);
        Assert.True(updated.UpdatedAt >= original.UpdatedAt);
    }

    [Fact]
    public async Task UpdateTaskStatusAsync_WhenTaskMissing_ReturnsNull()
    {
        // Act
        var result = await _sut.UpdateTaskStatusAsync(Guid.NewGuid(), TaskItemStatus.Completed);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task UpdateTaskStatusAsync_WhenTaskExist_ReturnsSuccess()
    {
        // Arrange
        var original = await _sut.CreateTaskAsync(
            new TaskItem
            {
                Title = "Original",
                Description = "First",
                Priority = TaskPriority.Low,
                Status = TaskItemStatus.Pending,
                Tags = new List<string> { "initial" }
            }
        );

        // Act
        var result = await _sut.UpdateTaskStatusAsync(original.Id, TaskItemStatus.InProgress);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(result.Status, TaskItemStatus.InProgress);
    }

    [Fact]
    public async Task DeleteTaskAsync_WhenTaskExists_ReturnsSuccess()
    {
        // Arrange
        var now = DateTime.UtcNow;
        var tasks = new[]
        {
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
                }
        };
        _repository.Seed(tasks);

        //Act
        var result = await _sut.DeleteTaskAsync(tasks[0].Id);

        //Assert
        Assert.True(result);
    }

    private sealed class InMemoryTaskRepository : ITaskRepository
    {
        private readonly Dictionary<Guid, TaskItem> _store = new();

        public void Seed(params TaskItem[] tasks)
        {
            foreach (var task in tasks)
            {
                if (task.Id == Guid.Empty)
                {
                    task.Id = Guid.NewGuid();
                }

                var normalized = Clone(task);
                _store[normalized.Id] = normalized;
            }
        }

        public Task<TaskItem> CreateTaskAsync(TaskItem task)
        {
            var clone = Clone(task);
            _store[clone.Id] = clone;
            return Task.FromResult(Clone(clone));
        }

        public Task<bool> DeleteTaskAsync(Guid id)
        {
            return Task.FromResult(_store.Remove(id));
        }

        public Task<(IReadOnlyList<TaskItem> Items, int TotalCount)> GetTasksAsync(
            int pageNumber,
            int pageSize,
            TaskItemStatus? status,
            TaskPriority? priority,
            string? sortBy,
            bool ascending
        )
        {
            var query = _store.Values.AsQueryable();

            if (status.HasValue)
            {
                query = query.Where(t => t.Status == status.Value);
            }

            if (priority.HasValue)
            {
                query = query.Where(t => t.Priority == priority.Value);
            }

            var items = query.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToList();
            return Task.FromResult(((IReadOnlyList<TaskItem>)items.Select(Clone).ToList(), query.Count()));
        }

        public Task<TaskItem?> GetTaskByIdAsync(Guid id)
        {
            return Task.FromResult(_store.TryGetValue(id, out var task) ? Clone(task) : null);
        }

        public Task<TaskItem?> UpdateTaskAsync(TaskItem task)
        {
            if (!_store.ContainsKey(task.Id))
            {
                return Task.FromResult<TaskItem?>(null);
            }

            _store[task.Id] = Clone(task);
            return Task.FromResult<TaskItem?>(Clone(task));
        }

        public Task<IEnumerable<TaskItem>> GetTasksByTagAsync(string tag)
        {
            var query = _store.Values.AsEnumerable();
            query = query.Where(a => a.Tags.Any(x => x.ToLower() == tag.ToLower()));
            return Task.FromResult(query);
        }

        private static TaskItem Clone(TaskItem task)
        {
            return new TaskItem
            {
                Id = task.Id,
                Title = task.Title,
                Description = task.Description,
                Status = task.Status,
                Priority = task.Priority,
                DueDate = task.DueDate,
                CreatedAt = task.CreatedAt,
                UpdatedAt = task.UpdatedAt,
                Tags = new List<string>(task.Tags)
            };
        }
    }
}
