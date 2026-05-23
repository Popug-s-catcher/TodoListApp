using TodoListApp.WebApi.Dto;

namespace TodoListApp.WebApp.Services.Interfaces;

public interface ITaskItemApiService : IModelService<TaskItemDto>
{
    Task<TaskItemDto> GetByIdDetailedAsync(int id);

    Task<IEnumerable<TaskItemDto>> GetAllAssignedTasksFilteredAsync(int userId, FilterTaskDto filterDto);
}
