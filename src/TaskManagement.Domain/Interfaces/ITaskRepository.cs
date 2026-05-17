using TaskManagement.Domain.Entities;
using TaskManagement.Domain.Enums;
using TaskStatus = TaskManagement.Domain.Enums.TaskStatus;

namespace TaskManagement.Domain.Interfaces;

public interface ITaskRepository
{
    Task<IEnumerable<TaskItem>> GetAllAsync(string? userId = null);
    Task<TaskItem?> GetByIdAsync(int id);
    Task<TaskItem> CreateAsync(TaskItem task);
    Task<TaskItem> UpdateAsync(TaskItem task);
    Task<bool> DeleteAsync(int id);
    Task<IEnumerable<TaskItem>> GetByStatusAsync(TaskStatus status, string? userId = null);
    Task<IEnumerable<TaskItem>> GetByPriorityAsync(TaskPriority priority, string? userId = null);
    Task<bool> ExistsAsync(int id);
}
