using TodoListApp.WebApi.Dto;

namespace TodoListApp.WebApp.Services.Interfaces;

public interface ITodoListApiService : IModelService<TodoListDto>
{
    Task<IEnumerable<TodoListDto>> GetAllUserListAsync(int userId);
}
