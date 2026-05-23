using TodoListApp.WebApi.Entities;

namespace TodoListApp.WebApi.Data.Interfaces;

public interface ITaskItemRepository : IRepository<TaskItem>
{
    Task<TaskItem?> GetByIdDetailedAsync(int id);

    Task<IEnumerable<TaskItem?>> GetAllAssignedTasksFilteredAsync(int userId, string? statusFilter, string? orderingField);

    Task<IEnumerable<TaskItem?>> SearchAsync(int? userId, int? todoListId, string? title, DateTime? createdAt, DateTime? dueDate);

    Task<IEnumerable<TaskItem?>> GetTasksByTagAsync(int userId, int tagId);
}
