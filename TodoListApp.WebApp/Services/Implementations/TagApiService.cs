using System.Net;
using Mapster;
using TodoListApp.WebApi.Dto;
using TodoListApp.WebApp.Services.Interfaces;
using TodoListApp.WebApp.Services.Validation;
using TodoListApp.WebApp.WebApiModels;

namespace TodoListApp.WebApp.Services.Implementations;

public class TagApiService(IHttpClientFactory factory)
    : ITagApiService
{
    private readonly HttpClient httpClient = factory.CreateClient("TodoApi");

    public async Task<IEnumerable<TagDto>> GetAllAsync()
    {
        try
        {
            var tags = await this.httpClient.GetFromJsonAsync<IEnumerable<TagWebApiModel>>("api/tag");
            return tags?.Adapt<IEnumerable<TagDto>>() ??
                [];
        }
        catch (HttpRequestException ex)
        {
            throw new TodoListApiException("Failed to retrieve tags from the API.", (int)(ex.StatusCode ?? HttpStatusCode.InternalServerError), ex);
        }
        catch (TaskCanceledException ex)
        {
            throw new TodoListApiException("The request to retrieve tags was canceled or timed out.", 408, ex);
        }
        catch (Exception ex)
        {
            throw new TodoListApiException("An unexpected error occurred while retrieving tags.", 500, ex);
        }
    }

    public async Task<TagDto> GetByIdAsync(int id)
    {
        try
        {
            var tag = await this.httpClient.GetFromJsonAsync<TagWebApiModel>($"api/tag/{id}");
            return tag == null
                ? throw new TodoListApiException($"Tag with id {id} not found.", 404)
                : tag.Adapt<TagDto>();
        }
        catch (HttpRequestException ex)
        {
            throw new TodoListApiException($"Failed to retrieve tag {id}.", (int)(ex.StatusCode ?? HttpStatusCode.InternalServerError), ex);
        }
        catch (TaskCanceledException ex)
        {
            throw new TodoListApiException($"Request for tag {id} timed out.", 408, ex);
        }
        catch (Exception ex)
        {
            throw new TodoListApiException($"Unexpected error while fetching tag {id}.", 500, ex);
        }
    }

    public async Task<IEnumerable<TagDto>> GetTagsForUserAsync(int userId)
    {
        try
        {
            var tags = await this.httpClient.GetFromJsonAsync<IEnumerable<TagWebApiModel>>($"api/tag/user/{userId}");
            return tags?.Adapt<IEnumerable<TagDto>>() ??
                [];
        }
        catch (HttpRequestException ex)
        {
            throw new TodoListApiException("Failed to retrieve user tags from the API.", (int)(ex.StatusCode ?? HttpStatusCode.InternalServerError), ex);
        }
        catch (TaskCanceledException ex)
        {
            throw new TodoListApiException("The request to retrieve user tags was canceled or timed out.", 408, ex);
        }
        catch (Exception ex)
        {
            throw new TodoListApiException("An unexpected error occurred while retrieving user tags.", 500, ex);
        }
    }

    public async Task<TagDto> AddAsync(TagDto model)
    {
        ValidateTagDto(model);

        try
        {
            var tagWebApiModel = model.Adapt<TagWebApiModel>();
            var response = await this.httpClient.PostAsJsonAsync("api/tag", tagWebApiModel);
            response.EnsureSuccessStatusCode();

            var createdTag = await response.Content.ReadFromJsonAsync<TagWebApiModel>();
            return createdTag == null
                ? throw new TodoListApiException("API returned empty response after tag creation.", 500)
                : createdTag.Adapt<TagDto>();
        }
        catch (HttpRequestException ex)
        {
            throw new TodoListApiException("Failed to create tag.", (int)(ex.StatusCode ?? HttpStatusCode.InternalServerError), ex);
        }
        catch (TaskCanceledException ex)
        {
            throw new TodoListApiException("Create request timed out.", 408, ex);
        }
        catch (Exception ex)
        {
            throw new TodoListApiException("Unexpected error while creating tag.", 500, ex);
        }
    }

    public async Task UpdateAsync(int id, TagDto model)
    {
        ValidateTagDto(model);

        try
        {
            var tagWebApiModel = model.Adapt<TagWebApiModel>();
            var response = await this.httpClient.PutAsJsonAsync($"api/tag/{id}", tagWebApiModel);
            response.EnsureSuccessStatusCode();
        }
        catch (HttpRequestException ex)
        {
            throw new TodoListApiException($"Failed to update tag {id}.", (int)(ex.StatusCode ?? HttpStatusCode.InternalServerError), ex);
        }
        catch (TaskCanceledException ex)
        {
            throw new TodoListApiException($"Update request for tag {id} timed out.", 408, ex);
        }
        catch (Exception ex)
        {
            throw new TodoListApiException($"Unexpected error while updating tag {id}.", 500, ex);
        }
    }

    public async Task DeleteAsync(int id)
    {
        try
        {
            var response = await this.httpClient.DeleteAsync($"api/tag/{id}");
            response.EnsureSuccessStatusCode();
        }
        catch (HttpRequestException ex)
        {
            throw new TodoListApiException($"Failed to delete tag {id}.", (int)(ex.StatusCode ?? HttpStatusCode.InternalServerError), ex);
        }
        catch (TaskCanceledException ex)
        {
            throw new TodoListApiException($"Delete request for tag {id} timed out.", 408, ex);
        }
        catch (Exception ex)
        {
            throw new TodoListApiException($"Unexpected error while deleting tag {id}.", 500, ex);
        }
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
