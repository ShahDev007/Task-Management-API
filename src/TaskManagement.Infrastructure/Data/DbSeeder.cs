using Microsoft.EntityFrameworkCore;
using TaskManagement.Domain.Entities;

namespace TaskManagement.Infrastructure.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(AppDbContext context)
    {
        await context.Database.MigrateAsync();

        if (await context.Users.AnyAsync()) return;

        var admin = new AppUser
        {
            Id = Guid.NewGuid().ToString(),
            Username = "admin",
            Email = "admin@taskmanager.com",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin@123"),
            Role = "Admin",
            CreatedAt = DateTime.UtcNow
        };

        var user = new AppUser
        {
            Id = Guid.NewGuid().ToString(),
            Username = "johndoe",
            Email = "john@taskmanager.com",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("User@123"),
            Role = "User",
            CreatedAt = DateTime.UtcNow
        };

        context.Users.AddRange(admin, user);
        await context.SaveChangesAsync();

        context.Tasks.AddRange(
            new TaskItem
            {
                Title = "Set up project infrastructure",
                Description = "Initialize the repository and CI/CD pipeline",
                Status = Domain.Enums.TaskStatus.Done,
                Priority = Domain.Enums.TaskPriority.High,
                CreatedByUserId = admin.Id,
                CreatedAt = DateTime.UtcNow.AddDays(-5)
            },
            new TaskItem
            {
                Title = "Design database schema",
                Description = "Define all entity models and relationships",
                Status = Domain.Enums.TaskStatus.InProgress,
                Priority = Domain.Enums.TaskPriority.High,
                DueDate = DateTime.UtcNow.AddDays(2),
                CreatedByUserId = user.Id,
                CreatedAt = DateTime.UtcNow.AddDays(-2)
            },
            new TaskItem
            {
                Title = "Write unit tests",
                Description = "Cover all service methods with unit tests",
                Status = Domain.Enums.TaskStatus.Todo,
                Priority = Domain.Enums.TaskPriority.Medium,
                DueDate = DateTime.UtcNow.AddDays(7),
                CreatedByUserId = user.Id,
                CreatedAt = DateTime.UtcNow
            }
        );

        await context.SaveChangesAsync();
    }
}
