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
        return _taskRepository.GetTaskByIdAsync(id);
    }

    public async Task<TaskItem> CreateTaskAsync(TaskItem task)
    {
        if (task.DueDate < DateTime.Today)
            throw new ArgumentException("Due date cannot be in the past.");
        return await _taskRepository.CreateTaskAsync(task);
    }

    public async Task<TaskItem?> UpdateTaskAsync(Guid id, TaskItem task)
    {
        var existingTask = await _taskRepository.GetTaskByIdAsync(id);

        if (existingTask == null)
            return null;

        existingTask.Title = task.Title;
        existingTask.Description = task.Description;
        existingTask.Priority = task.Priority;
        existingTask.Status = task.Status;
        existingTask.DueDate = task.DueDate;
        existingTask.Tags = task.Tags;
        existingTask.UpdatedAt = DateTime.Now;

        return await _taskRepository.UpdateTaskAsync(existingTask);
    }

    public async Task<bool> DeleteTaskAsync(Guid id)
    {
        return await _taskRepository.DeleteTaskAsync(id);
    }

    public async Task<TaskItem?> UpdateTaskStatusAsync(Guid id, TaskItemStatus status)
    {
        var existingTask = await _taskRepository.GetTaskByIdAsync(id);
        if (existingTask == null)
            return null;

        existingTask.Status = status;
        existingTask.UpdatedAt = DateTime.Now;
        return await _taskRepository.UpdateTaskAsync(existingTask);
    }
    
    public async Task<IEnumerable<TaskItem>> GetTasksByTagAsync(string tag)
    {
        return await _taskRepository.GetTasksByTagAsync(tag);
    }
}
