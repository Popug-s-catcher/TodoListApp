using Microsoft.EntityFrameworkCore;
using TodoListApp.WebApi.Data.Interfaces;
using TodoListApp.WebApi.Entities;

namespace TodoListApp.WebApi.Data.Repositories;

public class TaskItemRepository(TodoListDbContext context)
    : ITaskItemRepository
{
    #region StatusFilter
    public static readonly string Completed = "Completed";
    public static readonly string Active = "Active";
    #endregion
    #region OrderingField
    public static readonly string Title = "Title";
    public static readonly string DueDate = "DueDate";
    #endregion
    private readonly TodoListDbContext context = context;

    public async Task<IEnumerable<TaskItem?>> GetAllAsync()
    {
        return await this.context.TaskItems
            .Select(p => p)
            .ToListAsync();
    }

    public async Task<IEnumerable<TaskItem?>> GetTasksByTagAsync(int userId, int tagId)
    {
        return await this.context.TaskItems
            .Include(p => p.TodoList)
            .Select(p => p)
            .Where(p => p.AssignedUserId == userId && p.Tags.Any(t => t.Id == tagId))
            .ToListAsync();
    }

    public async Task<IEnumerable<TaskItem?>> GetAllAssignedTasksFilteredAsync(int userId, string? statusFilter, string? orderingField)
    {
        var query = this.context.TaskItems.Where(p => p.AssignedUserId == userId);

        if (statusFilter != null)
        {
            if (statusFilter.Equals(Active, StringComparison.OrdinalIgnoreCase))
            {
                query = query.Where(p => p.Status != Completed);
            }
            else
            {
                query = query.Where(p => p.Status == statusFilter);
            }
        }

        if (orderingField != null)
        {
            if (orderingField.Equals(Title, StringComparison.OrdinalIgnoreCase))
            {
                query = query.OrderBy(p => p.Title).ThenBy(p => p.CreatedAt);
            }
            else if (orderingField.Equals(DueDate, StringComparison.OrdinalIgnoreCase))
            {
                query = query.OrderBy(p => p.DueDate).ThenBy(p => p.CreatedAt);
            }
            else
            {
                query = query.OrderBy(p => p.CreatedAt);
            }
        }
        else
        {
            query = query.OrderBy(p => p.CreatedAt);
        }

        return await query
            .Include(p => p.TodoList)
            .ToListAsync();
    }

    public async Task<IEnumerable<TaskItem?>> SearchAsync(int? userId, int? todoListId, string? title, DateTime? createdAt, DateTime? dueDate)
    {
        var query = this.context.TaskItems.AsQueryable();

        if (userId.HasValue)
        {
            query = query.Where(t => t.AssignedUserId == userId.Value);
        }
        else if (todoListId.HasValue)
        {
            query = query.Where(t => t.TodoListId == todoListId.Value);
        }

        if (!string.IsNullOrEmpty(title))
        {
            query = query.Where(t => t.Title.Contains(title));
        }
        else if (createdAt.HasValue)
        {
            var startDate = createdAt.Value.Date;
            var endDate = startDate.AddDays(1);
            query = query.Where(t => t.CreatedAt >= startDate && t.CreatedAt < endDate);
        }
        else if (dueDate.HasValue)
        {
            var startDate = dueDate.Value.Date;
            var endDate = startDate.AddDays(1);
            query = query.Where(t => t.DueDate.HasValue && t.DueDate.Value >= startDate && t.DueDate.Value < endDate);
        }

        query = query.OrderBy(t => t.CreatedAt);

        return await query
            .Include(p => p.TodoList)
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
                .Include(p => p.TodoList)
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
