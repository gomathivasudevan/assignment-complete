using System;
using System.Collections.Generic;
using TaskManagementApi.Features.Tasks.Models;

namespace TaskManagementApi.Features.Tasks;

public class TaskService : ITaskService
{
    private readonly ITaskRepository _taskRepository;

    public TaskService(ITaskRepository taskRepository)
    {
        _taskRepository = taskRepository;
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
        var normalizedPageNumber = pageNumber < 1 ? 1 : pageNumber;
        var normalizedPageSize = pageSize is < 1 or > 100 ? 10 : pageSize;

        return _taskRepository.GetTasksAsync(
            normalizedPageNumber,
            normalizedPageSize,
            status,
            priority,
            sortBy,
            ascending
        );
    }

    public Task<TaskItem?> GetTaskByIdAsync(Guid id)
    {
        throw new NotImplementedException("Implement single-task retrieval logic as part of the challenge.");
    }

    public Task<TaskItem> CreateTaskAsync(TaskItem task)
    {
        throw new NotImplementedException("Implement task creation logic as part of the challenge.");
    }

    public Task<TaskItem?> UpdateTaskAsync(Guid id, TaskItem task)
    {
        throw new NotImplementedException("Implement task update logic as part of the challenge.");
    }

    public Task<bool> DeleteTaskAsync(Guid id)
    {
        throw new NotImplementedException("Implement task deletion logic as part of the challenge.");
    }

    public Task<TaskItem?> UpdateTaskStatusAsync(Guid id, TaskItemStatus status)
    {
        throw new NotImplementedException("Implement task status updates as part of the challenge.");
    }
}
