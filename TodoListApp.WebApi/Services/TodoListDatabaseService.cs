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
        _ = await this.context.TodoLists.AddAsync(entity);
    }

    public void Delete(TodoList entity)
    {
        _ = this.context.TodoLists.Remove(entity);
    }

    public async Task DeleteByIdAsync(int id)
    {
        var entity = await this.GetByIdAsync(id);

        if (entity != null)
        {
            this.Delete(entity);
        }
    }

    public void Update(TodoList entity)
    {
        if (entity != null)
        {
            this.context.Entry(entity).State = EntityState.Modified;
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
