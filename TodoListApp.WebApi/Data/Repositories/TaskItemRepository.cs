using Microsoft.EntityFrameworkCore;
using TodoListApp.WebApi.Data.Interfaces;
using TodoListApp.WebApi.Entities;

namespace TodoListApp.WebApi.Data.Repositories;

public class TaskItemRepository(TodoListDbContext context)
    : ITaskItemRepository
{
    private readonly TodoListDbContext context = context;

    public async Task<IEnumerable<TaskItem?>> GetAllAsync()
    {
        return await this.context.TaskItems
            .Select(p => p)
            .ToListAsync();
    }

    public async Task<IEnumerable<TaskItem?>> GetAllAssignedTasksAsync(int userId)
    {
        return await this.context.TaskItems
            .Select(p => p)
            .Where(p => p.AssignedUserId == userId)
            .ToListAsync();
    }

    public async Task<TaskItem?> GetByIdAsync(int id)
    {
        return await this.context.TaskItems.FindAsync(id);
    }

    public async Task<TaskItem?> GetByIdDetailedAsync(int id)
    {
        return await this.context.TaskItems
                .Include(t => t.AssignedUser)
                .Include(t => t.Tags)
                .Include(t => t.Comments)
                .OrderBy(t => t.CreatedAt)
                .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task AddAsync(TaskItem entity)
    {
        await this.context.TaskItems.AddAsync(entity);
        await this.context.SaveChangesAsync();
    }

    public void Delete(TaskItem entity)
    {
        this.context.TaskItems.Remove(entity);
    }

    public async Task DeleteByIdAsync(int id)
    {
        var entity = await this.GetByIdAsync(id);

        if (entity != null)
        {
            this.Delete(entity);
        }
    }

    public void Update(TaskItem entity)
    {
        if (entity != null)
        {
            this.context.Entry(entity).State = EntityState.Modified;
        }
    }
}
