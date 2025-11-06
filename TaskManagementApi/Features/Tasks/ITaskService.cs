using System.Collections.Generic;
using TaskManagementApi.Features.Tasks.Models;

namespace TaskManagementApi.Features.Tasks;

/// <summary>
/// Defines the business capabilities for working with tasks.
/// This layer coordinates domain rules before delegating to persistence.
/// </summary>
public interface ITaskService
{
    Task<(IReadOnlyList<TaskItem> Items, int TotalCount)> GetTasksAsync(
        int pageNumber,
        int pageSize,
        TaskItemStatus? status,
        TaskPriority? priority,
        string? sortBy,
        bool ascending
    );

    Task<TaskItem?> GetTaskByIdAsync(Guid id);

    Task<TaskItem> CreateTaskAsync(TaskItem task);

    Task<TaskItem?> UpdateTaskAsync(Guid id, TaskItem task);

    Task<bool> DeleteTaskAsync(Guid id);

    Task<TaskItem?> UpdateTaskStatusAsync(Guid id, TaskItemStatus status);
    Task<IEnumerable<TaskItem>>GetTasksByTagAsync(string tag);
}
