using TodoListApp.WebApi.Dto;

namespace TodoListApp.WebApi.Business.Interfaces;

public interface ITodoListService : IModelService<TodoListDto>
{
    Task<IEnumerable<TodoListDto>> GetAllUserListAsync(int userId);

    Task<TodoListDto> GetByIdDetailedAsync(int id);
}
