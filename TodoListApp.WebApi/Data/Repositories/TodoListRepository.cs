using Microsoft.EntityFrameworkCore;
using TodoListApp.WebApi.Data.Interfaces;
using TodoListApp.WebApi.Entities;

namespace TodoListApp.WebApi.Data.Repositories;

public class TodoListRepository(TodoListDbContext context)
    : ITodoListRepository
{
    private readonly TodoListDbContext context = context;

    public async Task<IEnumerable<TodoList?>> GetAllAsync()
    {
        return await this.context.TodoLists
            .Select(p => p)
            .ToListAsync();
    }

    public async Task<IEnumerable<TodoList?>> GetAllUserListAsync(int userId)
    {
        return await this.context.TodoLists
            .Where(t =>
                t.OwnerId == userId ||
                t.SharedUsers.Any(u => u.Id == userId))
            .ToListAsync();
    }

    public async Task<TodoList?> GetByIdAsync(int id)
    {
        return await this.context.TodoLists.FindAsync(id);
    }

    public async Task<TodoList?> GetByIdDetailedAsync(int id)
    {
        return await this.context.TodoLists
                .Include(r => r.Tasks)
                .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task AddAsync(TodoList entity)
    {
        await this.context.TodoLists.AddAsync(entity);
        await this.context.SaveChangesAsync();
    }

    public void Delete(TodoList entity)
    {
        this.context.TodoLists.Remove(entity);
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
