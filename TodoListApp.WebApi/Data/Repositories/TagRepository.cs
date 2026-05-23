using Microsoft.EntityFrameworkCore;
using TodoListApp.WebApi.Data.Interfaces;
using TodoListApp.WebApi.Entities;

namespace TodoListApp.WebApi.Data.Repositories;

public class TagRepository(TodoListDbContext context)
    : ITagRepository
{
    private readonly TodoListDbContext context = context;

    public async Task<IEnumerable<Tag?>> GetAllAsync()
    {
        return await this.context.Tags
            .Select(p => p)
            .Include(t => t.RelatedTasks)
            .ToListAsync();
    }

    public async Task<IEnumerable<Tag>> GetTagsForUserAsync(int userId)
    {
        return await this.context.Tags
            .Include(t => t.RelatedTasks)
            .Where(p => p.RelatedTasks.Any(t => t.AssignedUserId == userId))
            .ToListAsync();
    }

    public async Task<Tag?> GetByIdAsync(int id)
    {
        return await this.context.Tags
            .Include(t => t.RelatedTasks)
            .FirstOrDefaultAsync(t => t.Id == id);
    }

    public async Task AddAsync(Tag entity)
    {
        await this.context.Tags.AddAsync(entity);
        await this.context.SaveChangesAsync();
    }

    public void Delete(Tag entity)
    {
        this.context.Tags.Remove(entity);
    }

    public async Task DeleteByIdAsync(int id)
    {
        var entity = await this.GetByIdAsync(id);

        if (entity != null)
        {
            this.Delete(entity);
        }
    }

    public void Update(Tag entity)
    {
        if (entity != null)
        {
            this.context.Entry(entity).State = EntityState.Modified;
        }
    }
}
