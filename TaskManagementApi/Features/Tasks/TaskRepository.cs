using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using TaskManagementApi.Features.Tasks.Models;
using TaskManagementApi.Shared.Database;

namespace TaskManagementApi.Features.Tasks;

public class TaskRepository : ITaskRepository
{
    private static readonly Dictionary<string, Func<IQueryable<TaskItem>, bool, IQueryable<TaskItem>>> _sortOptions =
        new(StringComparer.OrdinalIgnoreCase)
        {
            ["created"] = (query, ascending) =>
                ascending ? query.OrderBy(t => t.CreatedAt) : query.OrderByDescending(t => t.CreatedAt),
            ["due"] = (query, ascending) =>
                ascending
                    ? query.OrderBy(t => t.DueDate ?? DateTime.MaxValue)
                    : query.OrderByDescending(t => t.DueDate ?? DateTime.MinValue),
            ["priority"] = (query, ascending) =>
                ascending ? query.OrderBy(t => t.Priority) : query.OrderByDescending(t => t.Priority),
            ["title"] = (query, ascending) =>
                ascending ? query.OrderBy(t => t.Title) : query.OrderByDescending(t => t.Title)
        };

    private readonly TaskManagementContext _context;

    public TaskRepository(TaskManagementContext context)
    {
        _context = context;
    }

    public async Task<(IReadOnlyList<TaskItem> Items, int TotalCount)> GetTasksAsync(
        int pageNumber,
        int pageSize,
        TaskItemStatus? status,
        TaskPriority? priority,
        string? sortBy,
        bool ascending
    )
    {
        var query = _context.Tasks.AsNoTracking().AsQueryable();

        if (status.HasValue)
        {
            query = query.Where(task => task.Status == status.Value);
        }

        if (priority.HasValue)
        {
            query = query.Where(task => task.Priority == priority.Value);
        }

        var totalRecords = await query.CountAsync();

        if (!string.IsNullOrWhiteSpace(sortBy) && _sortOptions.TryGetValue(sortBy, out var sort))
        {
            query = sort(query, ascending);
        }
        else
        {
            query = ascending
                ? query.OrderBy(task => task.CreatedAt)
                : query.OrderByDescending(task => task.CreatedAt);
        }

        var items = await query
            .Skip(Math.Max(pageNumber - 1, 0) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (items, totalRecords);
    }

    public Task<TaskItem?> GetTaskByIdAsync(Guid id)
    {
        throw new NotImplementedException("Implement single-task persistence lookup as part of the challenge.");
    }

    public Task<TaskItem> CreateTaskAsync(TaskItem task)
    {
        throw new NotImplementedException("Implement task persistence for creation as part of the challenge.");
    }

    public Task<TaskItem?> UpdateTaskAsync(TaskItem task)
    {
        throw new NotImplementedException("Implement task persistence for updates as part of the challenge.");
    }

    public Task<bool> DeleteTaskAsync(Guid id)
    {
        throw new NotImplementedException("Implement task deletion persistence as part of the challenge.");
    }
}
