using System.ComponentModel.DataAnnotations;
using TaskManagement.Domain.Enums;
using TaskStatus = TaskManagement.Domain.Enums.TaskStatus;

namespace TaskManagement.Application.DTOs.Tasks;

public class UpdateTaskDto
{
    [MinLength(1), MaxLength(200)]
    public string? Title { get; set; }

    [MaxLength(2000)]
    public string? Description { get; set; }

    public TaskStatus? Status { get; set; }

    public TaskPriority? Priority { get; set; }

    public DateTime? DueDate { get; set; }
}
