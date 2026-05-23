using TodoListApp.WebApi.Dto;

namespace TodoListApp.WebApi.Business.Interfaces;

public interface ITaskItemService : IModelService<TaskItemDto>
{
    Task<TaskItemDto> GetByIdDetailedAsync(int id);

    Task<IEnumerable<TaskItemDto?>> GetAllAssignedTasksAsync(int userId);
}
