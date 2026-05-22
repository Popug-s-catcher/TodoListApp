using Mapster;
using TodoListApp.WebApi.Business.Interfaces;
using TodoListApp.WebApi.Data.Interfaces;
using TodoListApp.WebApi.Dto;
using TodoListApp.WebApi.Entities;

namespace TodoListApp.WebApi.Business.Services;

public class TodoListService(IUnitOfWork unitOfWork)
    : ITodoListService
{
    private readonly IUnitOfWork unitOfWork = unitOfWork;

    public async Task<IEnumerable<TodoListDto>> GetAllAsync()
    {
        var todoLists = await this.unitOfWork.TodoListRepository.GetAllAsync();
        return todoLists.Adapt<IEnumerable<TodoListDto>>();
    }

    public async Task<IEnumerable<TodoListDto>> GetAllUserListAsync(int userId)
    {
        var todoLists = await this.unitOfWork.TodoListRepository.GetAllUserListAsync(userId);
        return todoLists.Adapt<IEnumerable<TodoListDto>>();
    }

    public async Task<TodoListDto> GetByIdAsync(int id)
    {
        var todoList = await this.unitOfWork.TodoListRepository.GetByIdAsync(id);
        return todoList!.Adapt<TodoListDto>();
    }

    public async Task<TodoListDto> GetByIdDetailedAsync(int id)
    {
        var todoList = await this.unitOfWork.TodoListRepository.GetByIdDetailedAsync(id);
        return todoList!.Adapt<TodoListDto>();
    }

    public async Task<TodoListDto> AddAsync(TodoListDto model)
    {
        ValidateTodoListDto(model);

        var todoListEntity = model.Adapt<TodoList>();
        await this.unitOfWork.TodoListRepository.AddAsync(todoListEntity);
        await this.unitOfWork.SaveAsync();

        // checking the appending
        var todoListCheck = await this.unitOfWork.TodoListRepository.GetByIdAsync(todoListEntity.Id);
        return todoListCheck!.Adapt<TodoListDto>();
    }

    public async Task UpdateAsync(TodoListDto model)
    {
        ValidateTodoListDto(model);

        var todoListEntity = model.Adapt<TodoList>();
        this.unitOfWork.TodoListRepository.Update(todoListEntity);
        await this.unitOfWork.SaveAsync();
    }

    public async Task DeleteAsync(int modelId)
    {
        await this.unitOfWork.TodoListRepository.DeleteByIdAsync(modelId);
        await this.unitOfWork.SaveAsync();
    }

    private static void ValidateTodoListDto(TodoListDto model)
    {
        if (model == null
            || string.IsNullOrWhiteSpace(model.Title)
            || string.IsNullOrWhiteSpace(model.Description))
        {
            throw new ArgumentNullException(nameof(model), "Title or description are required.");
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
