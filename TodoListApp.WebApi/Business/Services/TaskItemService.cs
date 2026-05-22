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
        var todoLists = await this.unitOfWork.TaskItemRepository.GetAllAsync();
        return todoLists.Adapt<IEnumerable<TaskItemDto>>();
    }

    public async Task<TaskItemDto> GetByIdAsync(int id)
    {
        var todoList = await this.unitOfWork.TaskItemRepository.GetByIdAsync(id);
        return todoList!.Adapt<TaskItemDto>();
    }

    public async Task<TaskItemDto> GetByIdDetailedAsync(int id)
    {
        var todoList = await this.unitOfWork.TaskItemRepository.GetByIdDetailedAsync(id);
        return todoList!.Adapt<TaskItemDto>();
    }

    public async Task<TaskItemDto> AddAsync(TaskItemDto model)
    {
        ValidateTaskItemDto(model);

        var todoListEntity = model.Adapt<TaskItem>();
        await this.unitOfWork.TaskItemRepository.AddAsync(todoListEntity);
        await this.unitOfWork.SaveAsync();

        // checking the appending
        var todoListCheck = await this.unitOfWork.TaskItemRepository.GetByIdAsync(todoListEntity.Id);
        return todoListCheck!.Adapt<TaskItemDto>();
    }

    public async Task UpdateAsync(TaskItemDto model)
    {
        ValidateTaskItemDto(model);

        model.UpdatedAt = DateTime.Now;
        var todoListEntity = model.Adapt<TaskItem>();
        this.unitOfWork.TaskItemRepository.Update(todoListEntity);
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

// Might be useful later
public enum TaskStatus
{
    NotStarted = 1,
    InProgress = 2,
    Completed = 3,
}
