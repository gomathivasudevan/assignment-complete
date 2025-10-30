using System.ComponentModel.DataAnnotations;
using TaskManagementApi.Features.Tasks.Models;
using TaskManagementApi.Features.Tasks.Validators;

namespace TaskManagementApi.Features.Tasks.DTOs;

public class UpdateTaskDto
{
    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [MaxLength(1000)]
    public string? Description { get; set; }

    public TaskItemStatus Status { get; set; }

    public TaskPriority Priority { get; set; }

    [FutureDate(ErrorMessage = "Due date cannot be in the past.")]
    public DateTime? DueDate { get; set; }

    public List<string> Tags { get; set; } = new();
}
