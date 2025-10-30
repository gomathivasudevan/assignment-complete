using System.ComponentModel.DataAnnotations;
using TaskManagementApi.Features.Tasks.Models;

namespace TaskManagementApi.Features.Tasks.DTOs;

public class UpdateTaskStatusDto
{
    [Required]
    public TaskItemStatus Status { get; set; }
}
