using Microsoft.AspNetCore.Authorization;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using TaskManagementApi.Features.Tasks.DTOs;
using TaskManagementApi.Features.Tasks.Models;
using TaskManagementApi.Shared.DTOs;

namespace TaskManagementApi.Features.Tasks;

[ApiController]
[Authorize]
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
    public async Task<ActionResult<TaskResponseDto>> GetTask(Guid id)
    {
        // TODO: Call TaskProvider.GetTaskAsync, return 404 when missing.

        var response = await _taskProvider.GetTaskAsync(id);
        if (response != null)
        {
            return Ok(response);
        }
        else
        {
            return NotFound("NO record found");
        }
    }

    /// <summary>
    /// TODO: Challenge – create a new task.
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<TaskResponseDto>> CreateTask([FromBody] CreateTaskDto createTaskDto)
    {
        // TODO: Validate input, call TaskProvider.CreateTaskAsync, and return 201 with location header.

        if (!ModelState.IsValid)
        {
            var errors = ModelState.Values.SelectMany(a => a.Errors).Select(a => a.ErrorMessage).ToList();
            return BadRequest(new { Errors = errors});
        }
        else
        {
            var response = await _taskProvider.CreateTaskAsync(createTaskDto);
            var locationUri = Url.Action("GetById", "Task", new { id = response.Id }, Request.Scheme);
            return Created(locationUri, response);
        }
    }

    /// <summary>
    /// TODO: Challenge – update an existing task.
    /// </summary>
    [HttpPut("{id}")]
    public async Task<ActionResult<TaskResponseDto>> UpdateTask(Guid id, [FromBody] UpdateTaskDto updateTaskDto)
    {
        // TODO: Call TaskProvider.UpdateTaskAsync, return 404 when missing, surface validation errors.

        if (!ModelState.IsValid)
        {
            var errors = ModelState.Values.SelectMany(a => a.Errors).Select(b => b.ErrorMessage).ToList();
            return BadRequest(new { Errors = errors });
        }
        else
        {
            var response = await _taskProvider.UpdateTaskAsync(id, updateTaskDto);
            return Ok(response);
        }
    }

    /// <summary>
    /// TODO: Challenge – delete a task.
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteTask(Guid id)
    {
        var isDeleted = await _taskProvider.DeleteTaskAsync(id);

        if (!isDeleted)
            return NotFound();
        else
            return NoContent();
    }

    /// <summary>
    /// TODO: Challenge – update only the task status.
    /// </summary>
    [HttpPatch("{id}/status")]
    public async Task<ActionResult<TaskResponseDto>> UpdateTaskStatus(
        Guid id,
        [FromBody] UpdateTaskStatusDto updateStatusDto
    )
    {
        // TODO: Call TaskProvider.UpdateTaskStatusAsync and map null to 404.
        var response = await _taskProvider.UpdateTaskStatusAsync(id, updateStatusDto);

        if (response == null)
            return NotFound();
        else
            return Ok(response);
    }

    [HttpGet("search")]
    public async Task<IActionResult> GetTasksByTag([FromQuery] string tag)
    {
        var response = await _taskProvider.GetTasksByTagAsync(tag);

        if (response == null)
            return NotFound();
        else
            return Ok(response);
    }

    [AllowAnonymous]
    [HttpPost("login")]
    public IActionResult Login([FromBody] LoginModel model)
    {
        if (model.Username == "testuser" && model.Password == "testpass")
        {
            var claims = new[]
            {
                new Claim(ClaimTypes.Name, model.Username),
                new Claim(ClaimTypes.Role, "Admin")
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("use_this_key_to_authenticate_app"));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: "TaskManagementApi",
                audience: "TaskManagementApi",
                claims: claims,
                expires: DateTime.Now.AddMinutes(30),
                signingCredentials: creds);

            return Ok(new { token = new JwtSecurityTokenHandler().WriteToken(token) });
        }

        return Unauthorized();
    }
}
