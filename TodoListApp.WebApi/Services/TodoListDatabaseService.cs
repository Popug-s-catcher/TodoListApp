using Microsoft.EntityFrameworkCore;
using TodoListApp.WebApi.Entities;
using TodoListApp.WebApi.Interfaces;

namespace TodoListApp.WebApi.Services;

public class TodoListDatabaseService(TodoListDbContext context)
    : ITodoListDatabaseService
{
    private readonly TodoListDbContext context = context;

    public async Task<IEnumerable<TodoList>> GetAllAsync()
    {
        return await this.context.TodoLists
            .Select(p => p)
            .ToListAsync();
    }

    public async Task<TodoList?> GetByIdAsync(int id)
    {
        return await this.context.TodoLists.FindAsync(id);
    }

    public async Task AddAsync(TodoList entity)
    {
        await this.context.TodoLists.AddAsync(entity);
        await this.context.SaveChangesAsync();
    }

    public async Task DeleteAsync(TodoList entity)
    {
        this.context.TodoLists.Remove(entity);
        await this.context.SaveChangesAsync();
    }

    public async Task DeleteByIdAsync(int id)
    {
        var entity = await this.GetByIdAsync(id);

        if (entity != null)
        {
            await this.DeleteAsync(entity);
        }
    }

    public async Task UpdateAsync(TodoList entity)
    {
        if (entity != null)
        {
            this.context.Entry(entity).State = EntityState.Modified;
            await this.context.SaveChangesAsync();
        }
    }
}

// Might be useful later
public enum TaskStatus
{
    NotStarted = 1,
    InProgress = 2,
    Completed = 3,
}
