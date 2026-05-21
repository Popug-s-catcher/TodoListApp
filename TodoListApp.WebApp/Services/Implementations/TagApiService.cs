using Mapster;
using TodoListApp.WebApi.Dto;
using TodoListApp.WebApp.Services.Interfaces;
using TodoListApp.WebApp.WebApiModels;

namespace TodoListApp.WebApp.Services.Implementations;

public class TagApiService(IHttpClientFactory factory)
    : ITagApiService
{
    private readonly HttpClient httpClient = factory.CreateClient("TodoApi");

    // TODO resolve the logger and error handling
    public async Task<IEnumerable<TagDto>> GetAllAsync()
    {
        var taskItems = await this.httpClient.GetFromJsonAsync<TagWebApiModel>("api/taskitem");
        return taskItems!.Adapt<IEnumerable<TagDto>>();
    }

    public async Task<TagDto> GetByIdAsync(int id)
    {
        var taskItem = await this.httpClient.GetFromJsonAsync<TagWebApiModel>($"api/taskitem/{id}");
        return taskItem!.Adapt<TagDto>();
    }

    public async Task<TagDto> AddAsync(TagDto model)
    {
        ValidateTodoListDto(model);

        var taskItemWebApiModel = model.Adapt<TagWebApiModel>();
        var responseTaskItem = await this.httpClient.PostAsJsonAsync("api/taskitem", taskItemWebApiModel);

        // checking the appending
        return responseTaskItem!.Adapt<TagDto>();
    }

    public async Task UpdateAsync(int id, TagDto model)
    {
        ValidateTodoListDto(model);

        var todoListWebApiModel = model.Adapt<TagWebApiModel>();
        await this.httpClient.PutAsJsonAsync($"api/taskitem/{id}", todoListWebApiModel);
    }

    public async Task DeleteAsync(int id)
    {
        await this.httpClient.DeleteAsync($"api/taskitem/{id}");
    }

    private static void ValidateTodoListDto(TagDto model)
    {
        if (model == null
            || string.IsNullOrWhiteSpace(model.Name))
        {
            throw new ArgumentNullException(nameof(model), "Title or description are required.");
        }
    }
}
