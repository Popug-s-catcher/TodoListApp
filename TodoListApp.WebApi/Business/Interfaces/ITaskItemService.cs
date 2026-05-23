using TodoListApp.WebApi.Dto;

namespace TodoListApp.WebApi.Business.Interfaces;

public interface ITaskItemService : IModelService<TaskItemDto>
{
    Task<TaskItemDto> GetByIdDetailedAsync(int id);

    Task<IEnumerable<TaskItemDto?>> GetAllAssignedTasksFilteredAsync(int userId, FilterTaskDto filter);

    Task<IEnumerable<TaskItemDto?>> SearchAsync(int? userId, int? todoListId, SearchDto search);

    Task<IEnumerable<TaskItemDto?>> GetTasksByTagAsync(int userId, int tagId);
}
