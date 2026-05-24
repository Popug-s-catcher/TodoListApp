using System.Net;
using Mapster;
using TodoListApp.WebApi.Dto;
using TodoListApp.WebApp.Services.Interfaces;
using TodoListApp.WebApp.Services.Validation;
using TodoListApp.WebApp.WebApiModels;

namespace TodoListApp.WebApp.Services.Implementations;

public class TaskItemApiService(IHttpClientFactory factory)
    : ITaskItemApiService
{
    private const string RetrieveFault = "Failed to retrieve tasks from the API.";
    private const string RequestCanceled = "The request to retrieve tasks was canceled or timed out.";
    private const string UnexpectedError = "An unexpected error occurred while retrieving tasks.";
    private readonly HttpClient httpClient = factory.CreateClient("TodoApi");

    public async Task<IEnumerable<TaskItemDto>> GetAllAsync()
    {
        try
        {
            var taskItems = await this.httpClient.GetFromJsonAsync<IEnumerable<TaskItemWebApiModel>>("api/taskitem");
            return taskItems!.Adapt<IEnumerable<TaskItemDto>>();
        }
        catch (HttpRequestException ex)
        {
            throw new TodoListApiException(RetrieveFault, (int)(ex.StatusCode ?? HttpStatusCode.InternalServerError), ex);
        }
        catch (TaskCanceledException ex)
        {
            throw new TodoListApiException(RequestCanceled, 408, ex);
        }
        catch (Exception ex)
        {
            throw new TodoListApiException(UnexpectedError, 500, ex);
        }
    }

    public async Task<IEnumerable<TaskItemDto>> GetAllAssignedTasksFilteredAsync(int userId, FilterTaskDto filterDto)
    {
        try
        {
            var filter = filterDto.Adapt<FilterTaskWebApiModel>();
            var response = await this.httpClient.PostAsJsonAsync($"api/taskitem/assigned/{userId}", filter);
            response.EnsureSuccessStatusCode();

            var taskItems = await response.Content.ReadFromJsonAsync<IEnumerable<TaskItemWebApiModel>>();

            return taskItems!.Adapt<IEnumerable<TaskItemDto>>();
        }
        catch (HttpRequestException ex)
        {
            throw new TodoListApiException(RetrieveFault, (int)(ex.StatusCode ?? HttpStatusCode.InternalServerError), ex);
        }
        catch (TaskCanceledException ex)
        {
            throw new TodoListApiException(RequestCanceled, 408, ex);
        }
        catch (Exception ex)
        {
            throw new TodoListApiException(UnexpectedError, 500, ex);
        }
    }

    public async Task<IEnumerable<TaskItemDto>> SearchAsync(int userId, SearchDto searchModel)
    {
        try
        {
            var searchWebApiModel = searchModel.Adapt<SearchWebApiModel>();
            var response = await this.httpClient.PostAsJsonAsync($"api/taskitem/search/{userId}", searchWebApiModel);
            response.EnsureSuccessStatusCode();

            var taskItems = await response.Content.ReadFromJsonAsync<IEnumerable<TaskItemWebApiModel>>();
            return taskItems!.Adapt<IEnumerable<TaskItemDto>>();
        }
        catch (HttpRequestException ex)
        {
            throw new TodoListApiException("Failed to search tasks.", (int)(ex.StatusCode ?? HttpStatusCode.InternalServerError), ex);
        }
        catch (TaskCanceledException ex)
        {
            throw new TodoListApiException("Search request timed out.", 408, ex);
        }
        catch (Exception ex)
        {
            throw new TodoListApiException("Unexpected error while searching tasks.", 500, ex);
        }
    }

    public async Task<IEnumerable<TaskItemDto>> SearchByTodoListAsync(int todoListId, SearchDto searchModel)
    {
        try
        {
            var searchWebApiModel = searchModel.Adapt<SearchWebApiModel>();
            var response = await this.httpClient.PostAsJsonAsync($"api/taskitem/search-by-todoList/{todoListId}", searchWebApiModel);
            response.EnsureSuccessStatusCode();

            var taskItems = await response.Content.ReadFromJsonAsync<IEnumerable<TaskItemWebApiModel>>();
            return taskItems!.Adapt<IEnumerable<TaskItemDto>>();
        }
        catch (HttpRequestException ex)
        {
            throw new TodoListApiException("Failed to search tasks.", (int)(ex.StatusCode ?? HttpStatusCode.InternalServerError), ex);
        }
        catch (TaskCanceledException ex)
        {
            throw new TodoListApiException("Search request timed out.", 408, ex);
        }
        catch (Exception ex)
        {
            throw new TodoListApiException("Unexpected error while searching tasks.", 500, ex);
        }
    }

    public async Task<IEnumerable<TaskItemDto>> GetTasksByTagAsync(int userId, int tagId)
    {
        try
        {
            var tasks = await this.httpClient.GetFromJsonAsync<IEnumerable<TaskItemWebApiModel>>($"api/task/user/{userId}/tag/{tagId}");
            return tasks?.Adapt<IEnumerable<TaskItemDto>>() ??
                [];
        }
        catch (HttpRequestException ex)
        {
            throw new TodoListApiException(RetrieveFault, (int)(ex.StatusCode ?? HttpStatusCode.InternalServerError), ex);
        }
        catch (TaskCanceledException ex)
        {
            throw new TodoListApiException(RequestCanceled, 408, ex);
        }
        catch (Exception ex)
        {
            throw new TodoListApiException(UnexpectedError, 500, ex);
        }
    }

    public async Task<TaskItemDto> GetByIdAsync(int id)
    {
        try
        {
            var taskItem = await this.httpClient.GetFromJsonAsync<TaskItemWebApiModel>($"api/taskitem/{id}");
            return taskItem!.Adapt<TaskItemDto>();
        }
        catch (HttpRequestException ex)
        {
            throw new TodoListApiException(RetrieveFault, (int)(ex.StatusCode ?? HttpStatusCode.InternalServerError), ex);
        }
        catch (TaskCanceledException ex)
        {
            throw new TodoListApiException(RequestCanceled, 408, ex);
        }
        catch (Exception ex)
        {
            throw new TodoListApiException(UnexpectedError, 500, ex);
        }
    }

    public async Task<TaskItemDto> GetByIdDetailedAsync(int id)
    {
        try
        {
            var taskItem = await this.httpClient.GetFromJsonAsync<TaskItemWebApiModel>($"api/taskitem/detailed/{id}");
            return taskItem == null ? throw new TodoListApiException($"Tasks with id {id} not found.", 404) : taskItem.Adapt<TaskItemDto>();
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

    public async Task<TaskItemDto> AddAsync(TaskItemDto model)
    {
        ValidateTaskItemDto(model);

        try
        {
            var taskItemWebApiModel = model.Adapt<TaskItemWebApiModel>();
            var response = await this.httpClient.PostAsJsonAsync("api/taskitem", taskItemWebApiModel);
            response.EnsureSuccessStatusCode();

            // checking the appending
            var createdTaskItem = await response.Content.ReadFromJsonAsync<TaskItemWebApiModel>();

            return createdTaskItem == null
                ? throw new TodoListApiException("API returned empty response after creation.", 500)
                : createdTaskItem.Adapt<TaskItemDto>();
        }
        catch (HttpRequestException ex)
        {
            throw new TodoListApiException("Failed to create task.", (int)(ex.StatusCode ?? HttpStatusCode.InternalServerError), ex);
        }
        catch (TaskCanceledException ex)
        {
            throw new TodoListApiException("Create request timed out.", 408, ex);
        }
        catch (Exception ex)
        {
            throw new TodoListApiException("Unexpected error while creating task.", 500, ex);
        }
    }

    public async Task UpdateAsync(int id, TaskItemDto model)
    {
        ValidateTaskItemDto(model);

        try
        {
            var taskItemWebApiModel = model.Adapt<TaskItemWebApiModel>();
            await this.httpClient.PutAsJsonAsync($"api/taskitem/{id}", taskItemWebApiModel);
        }
        catch (HttpRequestException ex)
        {
            throw new TodoListApiException($"Failed to update task {id}.", (int)(ex.StatusCode ?? HttpStatusCode.InternalServerError), ex);
        }
        catch (TaskCanceledException ex)
        {
            throw new TodoListApiException($"Update request for task {id} timed out.", 408, ex);
        }
        catch (Exception ex)
        {
            throw new TodoListApiException($"Unexpected error while updating task {id}.", 500, ex);
        }
    }

    public async Task DeleteAsync(int id)
    {
        try
        {
            await this.httpClient.DeleteAsync($"api/taskitem/{id}");
        }
        catch (HttpRequestException ex)
        {
            throw new TodoListApiException($"Failed to delete task {id}.", (int)(ex.StatusCode ?? HttpStatusCode.InternalServerError), ex);
        }
        catch (TaskCanceledException ex)
        {
            throw new TodoListApiException($"Delete request for task {id} timed out.", 408, ex);
        }
        catch (Exception ex)
        {
            throw new TodoListApiException($"Unexpected error while deleting task {id}.", 500, ex);
        }
    }

    private static void ValidateTaskItemDto(TaskItemDto model)
    {
        if (model == null
            || string.IsNullOrWhiteSpace(model.Title))
        {
            throw new ArgumentNullException(nameof(model), "Title or description are required.");
        }
    }
}
