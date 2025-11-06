using System;
using System.Collections.Generic;
using System.Linq;
using TaskManagementApi.Features.Tasks.DTOs;
using TaskManagementApi.Features.Tasks.Models;
using TaskManagementApi.Shared.DTOs;

namespace TaskManagementApi.Features.Tasks;

/// <summary>
/// Bridges HTTP-facing controllers and the domain services.
/// Responsible for translating DTOs, handling lightweight orchestration,
/// and keeping controller actions lean.
/// </summary>
public class TaskProvider
{
    private readonly ILogger<TaskProvider> _logger;
    private readonly ITaskService _taskService;

    public TaskProvider(ITaskService taskService, ILogger<TaskProvider> logger)
    {
        _taskService = taskService;
        _logger = logger;
    }

    public async Task<PagedResponse<TaskResponseDto>> GetTasksAsync(
        int pageNumber,
        int pageSize,
        TaskItemStatus? status,
        TaskPriority? priority,
        string? sortBy,
        string sortOrder
    )
    {
        var ascending = !string.Equals(sortOrder, "desc", StringComparison.OrdinalIgnoreCase);

        var normalizedPageNumber = Math.Max(pageNumber, 1);
        var normalizedPageSize = Math.Clamp(pageSize, 1, 100);

        _logger.LogDebug(
            "Fetching tasks slice: page {PageNumber}, size {PageSize}, sort {SortBy} {SortOrder}",
            normalizedPageNumber,
            normalizedPageSize,
            sortBy ?? "created",
            sortOrder
        );

        var (items, totalCount) = await _taskService.GetTasksAsync(
            normalizedPageNumber,
            normalizedPageSize,
            status,
            priority,
            sortBy,
            ascending
        );

        return new PagedResponse<TaskResponseDto>
        {
            Data = items.Select(MapToDto).ToList(),
            PageNumber = normalizedPageNumber,
            PageSize = normalizedPageSize,
            TotalRecords = totalCount
        };
    }

    public async Task<TaskResponseDto?> GetTaskAsync(Guid id)
    {
        var result = await _taskService.GetTaskByIdAsync(id);

        if (result != null)
            return MapToDto(result);
        else
            return null;
    }

    public async Task<TaskResponseDto> CreateTaskAsync(CreateTaskDto createTaskDto)
    {
        var taskItem = MapToEntity(createTaskDto);
        var result = await _taskService.CreateTaskAsync(taskItem);

        return MapToDto(result);
    }

    public async Task<TaskResponseDto?> UpdateTaskAsync(Guid id, UpdateTaskDto updateTaskDto)
    {
        var updatetaskItem = MapToEntity(updateTaskDto);
        var result = await _taskService.UpdateTaskAsync(id, updatetaskItem);

        if (result != null)
            return MapToDto(result);
        else
            return null;
    }

    public async Task<bool> DeleteTaskAsync(Guid id)
    {
        return await _taskService.DeleteTaskAsync(id);
    }

    public async Task<TaskResponseDto?> UpdateTaskStatusAsync(Guid id, UpdateTaskStatusDto updateTaskStatusDto)
    {
        var result = await _taskService.UpdateTaskStatusAsync(id, updateTaskStatusDto.Status);

        if (result != null)
            return MapToDto(result);
        else
            return null;
    }
    
    public async Task<IEnumerable<TaskResponseDto?>> GetTasksByTagAsync(string tag)
    {
        var result = await _taskService.GetTasksByTagAsync(tag);

        if (result != null)
            return result.Select(MapToDto).ToList();
        else
            return null;
    }

    private static TaskResponseDto MapToDto(TaskItem task)
    {
        return new TaskResponseDto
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

    private static TaskItem MapToEntity(CreateTaskDto dto)
    {
        return new TaskItem
        {
            Title = dto.Title?.Trim() ?? string.Empty,
            Description = dto.Description,
            Priority = dto.Priority,
            DueDate = dto.DueDate,
            Tags = dto.Tags.Select(tag => tag.Trim()).Where(tag => !string.IsNullOrWhiteSpace(tag)).ToList()
        };
    }

    private static TaskItem MapToEntity(UpdateTaskDto dto)
    {
        return new TaskItem
        {
            Title = dto.Title?.Trim() ?? string.Empty,
            Description = dto.Description,
            Status = dto.Status,
            Priority = dto.Priority,
            DueDate = dto.DueDate,
            Tags = dto.Tags.Select(tag => tag.Trim()).Where(tag => !string.IsNullOrWhiteSpace(tag)).ToList()
        };
    }
}
