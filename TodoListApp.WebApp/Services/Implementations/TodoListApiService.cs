using System.Net;
using Mapster;
using TodoListApp.WebApi.Dto;
using TodoListApp.WebApp.Services.Interfaces;
using TodoListApp.WebApp.Services.Validation;
using TodoListApp.WebApp.WebApiModels;

namespace TodoListApp.WebApp.Services.Implementations;

public class TodoListApiService(IHttpClientFactory factory)
        : ITodoListApiService
{
    private readonly HttpClient httpClient = factory.CreateClient("TodoApi");

    public async Task<IEnumerable<TodoListDto>> GetAllAsync()
    {
        try
        {
            var todoLists = await this.httpClient.GetFromJsonAsync<IEnumerable<TodoListWebApiModel>>("api/todolist");
            return todoLists!.Adapt<IEnumerable<TodoListDto>>();
        }
        catch (HttpRequestException ex)
        {
            throw new TodoListApiException("Failed to retrieve to-do lists from the API.", (int)(ex.StatusCode ?? HttpStatusCode.InternalServerError), ex);
        }
        catch (TaskCanceledException ex)
        {
            throw new TodoListApiException("The request to retrieve to-do lists was canceled or timed out.", 408, ex);
        }
        catch (Exception ex)
        {
            throw new TodoListApiException("An unexpected error occurred while retrieving to-do lists.", 500, ex);
        }
    }

    public async Task<IEnumerable<TodoListDto>> GetAllUserListAsync(int userId)
    {
        try
        {
            var todoLists = await this.httpClient.GetFromJsonAsync<IEnumerable<TodoListWebApiModel>>($"api/todolist/user-lists/{userId}");
            return todoLists!.Adapt<IEnumerable<TodoListDto>>();
        }
        catch (HttpRequestException ex)
        {
            throw new TodoListApiException("Failed to retrieve to-do lists from the API.", (int)(ex.StatusCode ?? HttpStatusCode.InternalServerError), ex);
        }
        catch (TaskCanceledException ex)
        {
            throw new TodoListApiException("The request to retrieve to-do lists was canceled or timed out.", 408, ex);
        }
        catch (Exception ex)
        {
            throw new TodoListApiException("An unexpected error occurred while retrieving to-do lists.", 500, ex);
        }
    }

    public async Task<TodoListDto> GetByIdAsync(int id)
    {
        try
        {
            var todoList = await this.httpClient.GetFromJsonAsync<TodoListWebApiModel>($"api/todolist/{id}");
            return todoList == null ? throw new TodoListApiException($"To-do list with id {id} not found.", 404) : todoList.Adapt<TodoListDto>();
        }
        catch (HttpRequestException ex)
        {
            throw new TodoListApiException($"Failed to retrieve to-do list {id}.", (int)(ex.StatusCode ?? HttpStatusCode.InternalServerError), ex);
        }
        catch (TaskCanceledException ex)
        {
            throw new TodoListApiException($"Request for to-do list {id} timed out.", 408, ex);
        }
        catch (Exception ex)
        {
            throw new TodoListApiException($"Unexpected error while fetching to-do list {id}.", 500, ex);
        }
    }

    public async Task<TodoListDto> GetByIdDetailedAsync(int id)
    {
        try
        {
            var todoList = await this.httpClient.GetFromJsonAsync<TodoListWebApiModel>($"api/todolist/detailed/{id}");
            return todoList == null ? throw new TodoListApiException($"To-do list with id {id} not found.", 404) : todoList.Adapt<TodoListDto>();
        }
        catch (HttpRequestException ex)
        {
            throw new TodoListApiException($"Failed to retrieve to-do list {id}.", (int)(ex.StatusCode ?? HttpStatusCode.InternalServerError), ex);
        }
        catch (TaskCanceledException ex)
        {
            throw new TodoListApiException($"Request for to-do list {id} timed out.", 408, ex);
        }
        catch (Exception ex)
        {
            throw new TodoListApiException($"Unexpected error while fetching to-do list {id}.", 500, ex);
        }
    }

    public async Task<TodoListDto> AddAsync(TodoListDto model)
    {
        ValidateTodoListDto(model);

        try
        {
            var todoListWebApiModel = model.Adapt<TodoListWebApiModel>();
            var response = await this.httpClient.PostAsJsonAsync("api/todolist", todoListWebApiModel);
            response.EnsureSuccessStatusCode();

            var createdTodoList = await response.Content.ReadFromJsonAsync<TodoListWebApiModel>();

            return createdTodoList == null
                ? throw new TodoListApiException("API returned empty response after creation.", 500)
                : createdTodoList.Adapt<TodoListDto>();
        }
        catch (HttpRequestException ex)
        {
            throw new TodoListApiException("Failed to create to-do list.", (int)(ex.StatusCode ?? HttpStatusCode.InternalServerError), ex);
        }
        catch (TaskCanceledException ex)
        {
            throw new TodoListApiException("Create request timed out.", 408, ex);
        }
        catch (Exception ex)
        {
            throw new TodoListApiException("Unexpected error while creating to-do list.", 500, ex);
        }
    }

    public async Task UpdateAsync(int id, TodoListDto model)
    {
        ValidateTodoListDto(model);

        try
        {
            var todoListWebApiModel = model.Adapt<TodoListWebApiModel>();
            var response = await this.httpClient.PutAsJsonAsync($"api/todolist/{id}", todoListWebApiModel);
            response.EnsureSuccessStatusCode();
        }
        catch (HttpRequestException ex)
        {
            throw new TodoListApiException($"Failed to update to-do list {id}.", (int)(ex.StatusCode ?? HttpStatusCode.InternalServerError), ex);
        }
        catch (TaskCanceledException ex)
        {
            throw new TodoListApiException($"Update request for to-do list {id} timed out.", 408, ex);
        }
        catch (Exception ex)
        {
            throw new TodoListApiException($"Unexpected error while updating to-do list {id}.", 500, ex);
        }
    }

    public async Task DeleteAsync(int id)
    {
        try
        {
            var response = await this.httpClient.DeleteAsync($"api/todolist/{id}");
            response.EnsureSuccessStatusCode();
        }
        catch (HttpRequestException ex)
        {
            throw new TodoListApiException($"Failed to delete to-do list {id}.", (int)(ex.StatusCode ?? HttpStatusCode.InternalServerError), ex);
        }
        catch (TaskCanceledException ex)
        {
            throw new TodoListApiException($"Delete request for to-do list {id} timed out.", 408, ex);
        }
        catch (Exception ex)
        {
            throw new TodoListApiException($"Unexpected error while deleting to-do list {id}.", 500, ex);
        }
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
