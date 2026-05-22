using Azure;
using Mapster;
using TodoListApp.WebApi.Dto;
using TodoListApp.WebApp.Services.Interfaces;
using TodoListApp.WebApp.WebApiModels;

namespace TodoListApp.WebApp.Services.Implementations;

public class TodoListApiService(IHttpClientFactory factory)
        : ITodoListApiService
{
    private readonly HttpClient httpClient = factory.CreateClient("TodoApi");

    // TODO resolve the logger and error handling
    public async Task<IEnumerable<TodoListDto>> GetAllAsync()
    {
        var todoLists = await this.httpClient.GetFromJsonAsync<IEnumerable<TodoListWebApiModel>>("api/todolist");
        return todoLists!.Adapt<IEnumerable<TodoListDto>>();
    }

    public async Task<TodoListDto> GetByIdAsync(int id)
    {
        var todoList = await this.httpClient.GetFromJsonAsync<TodoListWebApiModel>($"api/todolist/{id}");
        return todoList!.Adapt<TodoListDto>();
    }

    public async Task<TodoListDto> AddAsync(TodoListDto model)
    {
        ValidateTodoListDto(model);

        var todoListWebApiModel = model.Adapt<TodoListWebApiModel>();
        var responseTodoList = await this.httpClient.PostAsJsonAsync("api/todolist", todoListWebApiModel);

        // checking the appending
        var createdTodoList = await responseTodoList.Content.ReadFromJsonAsync<TodoListWebApiModel>();
        return createdTodoList!.Adapt<TodoListDto>();
    }

    public async Task UpdateAsync(int id, TodoListDto model)
    {
        ValidateTodoListDto(model);

        var todoListWebApiModel = model.Adapt<TodoListWebApiModel>();
        await this.httpClient.PutAsJsonAsync($"api/todolist/{id}", todoListWebApiModel);
    }

    public async Task DeleteAsync(int id)
    {
        await this.httpClient.DeleteAsync($"api/todolist/{id}");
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
