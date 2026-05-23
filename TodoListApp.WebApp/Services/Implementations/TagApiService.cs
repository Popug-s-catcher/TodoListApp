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
        var tags = await this.httpClient.GetFromJsonAsync<TagWebApiModel>("api/tag");
        return tags!.Adapt<IEnumerable<TagDto>>();
    }

    public async Task<TagDto> GetByIdAsync(int id)
    {
        var tag = await this.httpClient.GetFromJsonAsync<TagWebApiModel>($"api/tag/{id}");
        return tag!.Adapt<TagDto>();
    }

    public async Task<IEnumerable<TagDto>> GetTagsForUserAsync(int userId)
    {
        var tags = await this.httpClient.GetFromJsonAsync<IEnumerable<TagWebApiModel>>($"api/tag/user/{userId}");
        return tags?.Adapt<IEnumerable<TagDto>>() ??
            [];
    }

    public async Task<TagDto> AddAsync(TagDto model)
    {
        ValidateTagDto(model);

        var tagWebApiModel = model.Adapt<TagWebApiModel>();
        var responseTag = await this.httpClient.PostAsJsonAsync("api/tag", tagWebApiModel);

        // checking the appending
        return responseTag!.Adapt<TagDto>();
    }

    public async Task UpdateAsync(int id, TagDto model)
    {
        ValidateTagDto(model);

        var todoListWebApiModel = model.Adapt<TagWebApiModel>();
        await this.httpClient.PutAsJsonAsync($"api/tag/{id}", todoListWebApiModel);
    }

    public async Task DeleteAsync(int id)
    {
        await this.httpClient.DeleteAsync($"api/tag/{id}");
    }

    private static void ValidateTagDto(TagDto model)
    {
        if (model == null
            || string.IsNullOrWhiteSpace(model.Name))
        {
            throw new ArgumentNullException(nameof(model), "Tag's name is required.");
        }
    }
}
