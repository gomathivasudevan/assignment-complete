using System.Collections.Generic;
using TaskManagementApi.Features.Tasks.Models;

namespace TaskManagementApi.Features.Tasks;

/// <summary>
/// Repository interface for task management operations.
/// Keeps database concerns isolated from the higher layers.
/// </summary>
public interface ITaskRepository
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

    Task<TaskItem?> UpdateTaskAsync(TaskItem task);

    Task<bool> DeleteTaskAsync(Guid id);
    Task<IEnumerable<TaskItem>> GetTasksByTagAsync(string tag);
}
