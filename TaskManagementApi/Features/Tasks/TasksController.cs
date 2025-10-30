using TaskManagementApi.Features.Tasks.DTOs;
using TaskManagementApi.Features.Tasks.Models;
using TaskManagementApi.Shared.DTOs;

namespace TaskManagementApi.Features.Tasks;

[ApiController]
[Route("api/[controller]")]
public class TasksController : ControllerBase
{
    private readonly ILogger<TasksController> _logger;
    private readonly TaskProvider _taskProvider;

    public TasksController(ILogger<TasksController> logger, TaskProvider taskProvider)
    {
        _logger = logger;
        _taskProvider = taskProvider;
    }

    /// <summary>
    /// Retrieve all tasks with pagination support
    /// </summary>
    /// <param name="pageNumber">Page number (default: 1)</param>
    /// <param name="pageSize">Page size (default: 10)</param>
    /// <param name="status">Filter by status</param>
    /// <param name="priority">Filter by priority</param>
    /// <param name="sortBy">Sort by field (created, due, priority)</param>
    /// <param name="sortOrder">Sort order (asc, desc)</param>
    /// <returns>Paginated list of tasks</returns>
    [HttpGet]
    public async Task<ActionResult<PagedResponse<TaskResponseDto>>> GetTasks(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] TaskItemStatus? status = null,
        [FromQuery] TaskPriority? priority = null,
        [FromQuery] string? sortBy = null,
        [FromQuery] string sortOrder = "asc"
    )
    {
        _logger.LogInformation(
            "Fetching tasks page {PageNumber} (size {PageSize}) with sort {SortBy} {SortOrder}",
            pageNumber,
            pageSize,
            sortBy ?? "created",
            sortOrder
        );

        var response = await _taskProvider.GetTasksAsync(
            pageNumber,
            pageSize,
            status,
            priority,
            sortBy,
            sortOrder
        );

        return Ok(response);
    }

    /// <summary>
    /// TODO: Challenge – retrieve a specific task by ID.
    /// </summary>
    [HttpGet("{id}")]
    public Task<ActionResult<TaskResponseDto>> GetTask(Guid id)
    {
        // TODO: Call TaskProvider.GetTaskAsync, return 404 when missing.
        return Task.FromResult<ActionResult<TaskResponseDto>>(
            StatusCode(StatusCodes.Status501NotImplemented)
        );
    }

    /// <summary>
    /// TODO: Challenge – create a new task.
    /// </summary>
    [HttpPost]
    public Task<ActionResult<TaskResponseDto>> CreateTask([FromBody] CreateTaskDto createTaskDto)
    {
        // TODO: Validate input, call TaskProvider.CreateTaskAsync, and return 201 with location header.
        return Task.FromResult<ActionResult<TaskResponseDto>>(
            StatusCode(StatusCodes.Status501NotImplemented)
        );
    }

    /// <summary>
    /// TODO: Challenge – update an existing task.
    /// </summary>
    [HttpPut("{id}")]
    public Task<ActionResult<TaskResponseDto>> UpdateTask(Guid id, [FromBody] UpdateTaskDto updateTaskDto)
    {
        // TODO: Call TaskProvider.UpdateTaskAsync, return 404 when missing, surface validation errors.
        return Task.FromResult<ActionResult<TaskResponseDto>>(
            StatusCode(StatusCodes.Status501NotImplemented)
        );
    }

    /// <summary>
    /// TODO: Challenge – delete a task.
    /// </summary>
    [HttpDelete("{id}")]
    public Task<IActionResult> DeleteTask(Guid id)
    {
        // TODO: Call TaskProvider.DeleteTaskAsync and return 204 or 404.
        return Task.FromResult<IActionResult>(StatusCode(StatusCodes.Status501NotImplemented));
    }

    /// <summary>
    /// TODO: Challenge – update only the task status.
    /// </summary>
    [HttpPatch("{id}/status")]
    public Task<ActionResult<TaskResponseDto>> UpdateTaskStatus(
        Guid id,
        [FromBody] UpdateTaskStatusDto updateStatusDto
    )
    {
        // TODO: Call TaskProvider.UpdateTaskStatusAsync and map null to 404.
        return Task.FromResult<ActionResult<TaskResponseDto>>(
            StatusCode(StatusCodes.Status501NotImplemented)
        );
    }
}
