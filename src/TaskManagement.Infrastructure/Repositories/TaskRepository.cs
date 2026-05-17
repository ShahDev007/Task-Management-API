using Microsoft.EntityFrameworkCore;
using TaskManagement.Domain.Entities;
using TaskManagement.Domain.Enums;
using TaskManagement.Domain.Interfaces;
using TaskManagement.Infrastructure.Data;
using TaskStatus = TaskManagement.Domain.Enums.TaskStatus;

namespace TaskManagement.Infrastructure.Repositories;

public class TaskRepository : ITaskRepository
{
    private readonly AppDbContext _context;

    public TaskRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<TaskItem>> GetAllAsync(string? userId = null)
    {
        var query = _context.Tasks.Include(t => t.CreatedByUser).AsQueryable();
        if (userId is not null)
            query = query.Where(t => t.CreatedByUserId == userId);
        return await query.OrderByDescending(t => t.CreatedAt).ToListAsync();
    }

    public async Task<TaskItem?> GetByIdAsync(int id) =>
        await _context.Tasks.Include(t => t.CreatedByUser).FirstOrDefaultAsync(t => t.Id == id);

    public async Task<TaskItem> CreateAsync(TaskItem task)
    {
        _context.Tasks.Add(task);
        await _context.SaveChangesAsync();
        await _context.Entry(task).Reference(t => t.CreatedByUser).LoadAsync();
        return task;
    }

    public async Task<TaskItem> UpdateAsync(TaskItem task)
    {
        _context.Tasks.Update(task);
        await _context.SaveChangesAsync();
        return task;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var task = await _context.Tasks.FindAsync(id);
        if (task is null) return false;
        _context.Tasks.Remove(task);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<IEnumerable<TaskItem>> GetByStatusAsync(TaskStatus status, string? userId = null)
    {
        var query = _context.Tasks.Include(t => t.CreatedByUser)
            .Where(t => t.Status == status);
        if (userId is not null)
            query = query.Where(t => t.CreatedByUserId == userId);
        return await query.OrderByDescending(t => t.CreatedAt).ToListAsync();
    }

    public async Task<IEnumerable<TaskItem>> GetByPriorityAsync(TaskPriority priority, string? userId = null)
    {
        var query = _context.Tasks.Include(t => t.CreatedByUser)
            .Where(t => t.Priority == priority);
        if (userId is not null)
            query = query.Where(t => t.CreatedByUserId == userId);
        return await query.OrderByDescending(t => t.CreatedAt).ToListAsync();
    }

    public async Task<bool> ExistsAsync(int id) =>
        await _context.Tasks.AnyAsync(t => t.Id == id);
}
