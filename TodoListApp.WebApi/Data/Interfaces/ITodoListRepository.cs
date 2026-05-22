using TodoListApp.WebApi.Entities;

namespace TodoListApp.WebApi.Data.Interfaces;

public interface ITodoListRepository : IRepository<TodoList>
{
    Task<IEnumerable<TodoList?>> GetAllUserListAsync(int userId);

    Task<TodoList?> GetByIdDetailedAsync(int id);
}
