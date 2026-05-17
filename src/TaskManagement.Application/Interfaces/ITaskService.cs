using TaskManagement.Application.DTOs.Tasks;
using TaskManagement.Domain.Enums;
using TaskStatus = TaskManagement.Domain.Enums.TaskStatus;

namespace TaskManagement.Application.Interfaces;

public interface ITaskService
{
    Task<IEnumerable<TaskDto>> GetAllTasksAsync(string userId, string userRole);
    Task<TaskDto?> GetTaskByIdAsync(int id, string userId, string userRole);
    Task<TaskDto> CreateTaskAsync(CreateTaskDto dto, string userId);
    Task<TaskDto?> UpdateTaskAsync(int id, UpdateTaskDto dto, string userId, string userRole);
    Task<bool> DeleteTaskAsync(int id, string userId, string userRole);
    Task<IEnumerable<TaskDto>> GetTasksByStatusAsync(TaskStatus status, string userId, string userRole);
    Task<IEnumerable<TaskDto>> GetTasksByPriorityAsync(TaskPriority priority, string userId, string userRole);
}
