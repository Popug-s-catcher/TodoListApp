using Mapster;
using TodoListApp.WebApi.Business.Interfaces;
using TodoListApp.WebApi.Data.Interfaces;
using TodoListApp.WebApi.Dto;
using TodoListApp.WebApi.Entities;

namespace TodoListApp.WebApi.Business.Services;

public class TaskItemService(IUnitOfWork unitOfWork)
    : ITaskItemService
{
    private readonly IUnitOfWork unitOfWork = unitOfWork;

    public async Task<IEnumerable<TaskItemDto>> GetAllAsync()
    {
        var taskItems = await this.unitOfWork.TaskItemRepository.GetAllAsync();
        return taskItems.Adapt<IEnumerable<TaskItemDto>>();
    }

    public async Task<IEnumerable<TaskItemDto?>> GetTasksByTagAsync(int userId, int tagId)
    {
        var taskItems = await this.unitOfWork.TaskItemRepository.GetTasksByTagAsync(userId, tagId);
        return taskItems.Adapt<IEnumerable<TaskItemDto>>();
    }

    public async Task<IEnumerable<TaskItemDto?>> GetAllAssignedTasksFilteredAsync(int userId, FilterTaskDto filter)
    {
        var taskItems = await this.unitOfWork.TaskItemRepository.GetAllAssignedTasksFilteredAsync(userId, filter.StatusFilter, filter.SortingField);
        return taskItems.Adapt<IEnumerable<TaskItemDto>>();
    }

    public async Task<IEnumerable<TaskItemDto?>> SearchAsync(int? userId, int? todoListId, SearchDto search)
    {
        var taskItems = await this.unitOfWork.TaskItemRepository.SearchAsync(userId, todoListId, search.Title, search.CreatedAt, search.DueDate);
        return taskItems.Adapt<IEnumerable<TaskItemDto>>();
    }

    public async Task<TaskItemDto> GetByIdAsync(int id)
    {
        var taskItem = await this.unitOfWork.TaskItemRepository.GetByIdAsync(id);
        return taskItem!.Adapt<TaskItemDto>();
    }

    public async Task<TaskItemDto> GetByIdDetailedAsync(int id)
    {
        var taskItem = await this.unitOfWork.TaskItemRepository.GetByIdDetailedAsync(id);

        return taskItem!.Adapt<TaskItemDto>();
    }

    public async Task<TaskItemDto> AddAsync(TaskItemDto model)
    {
        ValidateTaskItemDto(model);

        var taskItemEntity = model.Adapt<TaskItem>();
        await this.unitOfWork.TaskItemRepository.AddAsync(taskItemEntity);
        await this.unitOfWork.SaveAsync();

        // checking the appending
        var taskItemCheck = await this.unitOfWork.TaskItemRepository.GetByIdAsync(taskItemEntity.Id);
        return taskItemCheck!.Adapt<TaskItemDto>();
    }

    public async Task UpdateAsync(TaskItemDto model)
    {
        ValidateTaskItemDto(model);

        model.UpdatedAt = DateTime.Now;
        var taskItemEntity = model.Adapt<TaskItem>();
        this.unitOfWork.TaskItemRepository.Update(taskItemEntity);
        await this.unitOfWork.SaveAsync();
    }

    public async Task DeleteAsync(int modelId)
    {
        await this.unitOfWork.TaskItemRepository.DeleteByIdAsync(modelId);
        await this.unitOfWork.SaveAsync();
    }

    private static void ValidateTaskItemDto(TaskItemDto model)
    {
        if (model == null
            || string.IsNullOrWhiteSpace(model.Title))
        {
            throw new ArgumentNullException(nameof(model), "Title is required.");
        }
    }
}
