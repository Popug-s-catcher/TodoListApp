using TodoListApp.WebApi.Dto;

namespace TodoListApp.WebApp.Services.Interfaces;

public interface ITaskItemApiService : IModelService<TaskItemDto>
{
    Task<TaskItemDto> GetByIdDetailedAsync(int id);

    Task<IEnumerable<TaskItemDto>> GetAllAssignedTasksFilteredAsync(int userId, FilterTaskDto filterDto);

    Task<IEnumerable<TaskItemDto>> SearchAsync(int userId, SearchDto searchModel);

    Task<IEnumerable<TaskItemDto>> SearchByTodoListAsync(int todoListId, SearchDto searchModel);

    Task<IEnumerable<TaskItemDto>> GetTasksByTagAsync(int userId, int tagId);
}
