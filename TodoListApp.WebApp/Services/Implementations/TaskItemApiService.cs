using Mapster;
using TodoListApp.WebApi.Dto;
using TodoListApp.WebApp.Services.Interfaces;
using TodoListApp.WebApp.WebApiModels;

namespace TodoListApp.WebApp.Services.Implementations;

public class TaskItemApiService(IHttpClientFactory factory)
    : ITaskItemApiService
{
    private readonly HttpClient httpClient = factory.CreateClient("TodoApi");

    // TODO resolve the logger and error handling
    public async Task<IEnumerable<TaskItemDto>> GetAllAsync()
    {
        var taskItems = await this.httpClient.GetFromJsonAsync<TaskItemWebApiModel>("api/taskitem");
        return taskItems!.Adapt<IEnumerable<TaskItemDto>>();
    }

    public async Task<TaskItemDto> GetByIdAsync(int id)
    {
        var taskItem = await this.httpClient.GetFromJsonAsync<TaskItemWebApiModel>($"api/taskitem/{id}");
        return taskItem!.Adapt<TaskItemDto>();
    }

    public async Task<TaskItemDto> AddAsync(TaskItemDto model)
    {
        ValidateTodoListDto(model);

        var taskItemWebApiModel = model.Adapt<TodoListWebApiModel>();
        var responseTaskItem = await this.httpClient.PostAsJsonAsync("api/taskitem", taskItemWebApiModel);

        // checking the appending
        return responseTaskItem!.Adapt<TaskItemDto>();
    }

    public async Task UpdateAsync(int id, TaskItemDto model)
    {
        ValidateTodoListDto(model);

        var todoListWebApiModel = model.Adapt<TodoListWebApiModel>();
        await this.httpClient.PutAsJsonAsync($"api/taskitem/{id}", todoListWebApiModel);
    }

    public async Task DeleteAsync(int id)
    {
        await this.httpClient.DeleteAsync($"api/taskitem/{id}");
    }

    private static void ValidateTodoListDto(TaskItemDto model)
    {
        if (model == null
            || string.IsNullOrWhiteSpace(model.Title)
            || string.IsNullOrWhiteSpace(model.Description))
        {
            throw new ArgumentNullException(nameof(model), "Title or description are required.");
        }
    }
}
