using TaskManagement.Application.DTOs.Tasks;
using TaskManagement.Application.Interfaces;
using TaskManagement.Domain.Entities;
using TaskManagement.Domain.Enums;
using TaskManagement.Domain.Interfaces;
using TaskStatus = TaskManagement.Domain.Enums.TaskStatus;

namespace TaskManagement.Application.Services;

public class TaskService : ITaskService
{
    private readonly ITaskRepository _taskRepository;

    public TaskService(ITaskRepository taskRepository)
    {
        _taskRepository = taskRepository;
    }

    public async Task<IEnumerable<TaskDto>> GetAllTasksAsync(string userId, string userRole)
    {
        var ownerFilter = userRole == "Admin" ? null : userId;
        var tasks = await _taskRepository.GetAllAsync(ownerFilter);
        return tasks.Select(MapToDto);
    }

    public async Task<TaskDto?> GetTaskByIdAsync(int id, string userId, string userRole)
    {
        var task = await _taskRepository.GetByIdAsync(id);
        if (task is null) return null;
        if (userRole != "Admin" && task.CreatedByUserId != userId) return null;
        return MapToDto(task);
    }

    public async Task<TaskDto> CreateTaskAsync(CreateTaskDto dto, string userId)
    {
        var task = new TaskItem
        {
            Title = dto.Title,
            Description = dto.Description,
            Priority = dto.Priority,
            DueDate = dto.DueDate,
            CreatedByUserId = userId,
            CreatedAt = DateTime.UtcNow
        };
        var created = await _taskRepository.CreateAsync(task);
        return MapToDto(created);
    }

    public async Task<TaskDto?> UpdateTaskAsync(int id, UpdateTaskDto dto, string userId, string userRole)
    {
        var task = await _taskRepository.GetByIdAsync(id);
        if (task is null) return null;
        if (userRole != "Admin" && task.CreatedByUserId != userId) return null;

        if (dto.Title is not null) task.Title = dto.Title;
        if (dto.Description is not null) task.Description = dto.Description;
        if (dto.Status is not null) task.Status = dto.Status.Value;
        if (dto.Priority is not null) task.Priority = dto.Priority.Value;
        if (dto.DueDate is not null) task.DueDate = dto.DueDate;
        task.UpdatedAt = DateTime.UtcNow;

        var updated = await _taskRepository.UpdateAsync(task);
        return MapToDto(updated);
    }

    public async Task<bool> DeleteTaskAsync(int id, string userId, string userRole)
    {
        var task = await _taskRepository.GetByIdAsync(id);
        if (task is null) return false;
        if (userRole != "Admin" && task.CreatedByUserId != userId) return false;
        return await _taskRepository.DeleteAsync(id);
    }

    public async Task<IEnumerable<TaskDto>> GetTasksByStatusAsync(TaskStatus status, string userId, string userRole)
    {
        var ownerFilter = userRole == "Admin" ? null : userId;
        var tasks = await _taskRepository.GetByStatusAsync(status, ownerFilter);
        return tasks.Select(MapToDto);
    }

    public async Task<IEnumerable<TaskDto>> GetTasksByPriorityAsync(TaskPriority priority, string userId, string userRole)
    {
        var ownerFilter = userRole == "Admin" ? null : userId;
        var tasks = await _taskRepository.GetByPriorityAsync(priority, ownerFilter);
        return tasks.Select(MapToDto);
    }

    private static TaskDto MapToDto(TaskItem task) => new()
    {
        Id = task.Id,
        Title = task.Title,
        Description = task.Description,
        Status = task.Status.ToString(),
        Priority = task.Priority.ToString(),
        DueDate = task.DueDate,
        CreatedAt = task.CreatedAt,
        UpdatedAt = task.UpdatedAt,
        CreatedByUserId = task.CreatedByUserId,
        CreatedByUsername = task.CreatedByUser?.Username
    };
}
