using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskManagement.Application.Common;
using TaskManagement.Application.DTOs.Tasks;
using TaskManagement.Application.Interfaces;
using TaskManagement.Domain.Enums;
using TaskStatus = TaskManagement.Domain.Enums.TaskStatus;

namespace TaskManagement.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
[Produces("application/json")]
public class TasksController : ControllerBase
{
    private readonly ITaskService _taskService;

    public TasksController(ITaskService taskService)
    {
        _taskService = taskService;
    }

    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)
        ?? User.FindFirstValue("sub")
        ?? throw new UnauthorizedAccessException("User identity not found.");

    private string UserRole => User.FindFirstValue(ClaimTypes.Role) ?? "User";

    /// <summary>Get all tasks. Admins see all; Users see only their own.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<TaskDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll()
    {
        var tasks = await _taskService.GetAllTasksAsync(UserId, UserRole);
        return Ok(ApiResponse<IEnumerable<TaskDto>>.Ok(tasks));
    }

    /// <summary>Get a task by ID.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<TaskDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id)
    {
        var task = await _taskService.GetTaskByIdAsync(id, UserId, UserRole);
        if (task is null) return NotFound(ApiResponse<TaskDto>.Fail("Task not found."));
        return Ok(ApiResponse<TaskDto>.Ok(task));
    }

    /// <summary>Create a new task.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<TaskDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateTaskDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ApiResponse<object>.Fail("Validation failed",
                ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage))));

        var task = await _taskService.CreateTaskAsync(dto, UserId);
        return CreatedAtAction(nameof(GetById), new { id = task.Id },
            ApiResponse<TaskDto>.Ok(task, "Task created successfully."));
    }

    /// <summary>Update an existing task.</summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<TaskDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateTaskDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ApiResponse<object>.Fail("Validation failed",
                ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage))));

        var task = await _taskService.UpdateTaskAsync(id, dto, UserId, UserRole);
        if (task is null) return NotFound(ApiResponse<TaskDto>.Fail("Task not found or access denied."));
        return Ok(ApiResponse<TaskDto>.Ok(task, "Task updated successfully."));
    }

    /// <summary>Delete a task. Admins can delete any task; Users only their own.</summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _taskService.DeleteTaskAsync(id, UserId, UserRole);
        if (!deleted) return NotFound(ApiResponse<object>.Fail("Task not found or access denied."));
        return NoContent();
    }

    /// <summary>Filter tasks by status.</summary>
    [HttpGet("filter/status/{status}")]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<TaskDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetByStatus(TaskStatus status)
    {
        var tasks = await _taskService.GetTasksByStatusAsync(status, UserId, UserRole);
        return Ok(ApiResponse<IEnumerable<TaskDto>>.Ok(tasks));
    }

    /// <summary>Filter tasks by priority.</summary>
    [HttpGet("filter/priority/{priority}")]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<TaskDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetByPriority(TaskPriority priority)
    {
        var tasks = await _taskService.GetTasksByPriorityAsync(priority, UserId, UserRole);
        return Ok(ApiResponse<IEnumerable<TaskDto>>.Ok(tasks));
    }

    /// <summary>Admin-only: view all tasks across all users.</summary>
    [HttpGet("admin/all")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<TaskDto>>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> GetAllAdmin()
    {
        var tasks = await _taskService.GetAllTasksAsync(UserId, "Admin");
        return Ok(ApiResponse<IEnumerable<TaskDto>>.Ok(tasks));
    }
}
