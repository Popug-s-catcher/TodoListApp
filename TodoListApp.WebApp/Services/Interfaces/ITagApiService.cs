using TodoListApp.WebApi.Dto;

namespace TodoListApp.WebApp.Services.Interfaces;

public interface ITagApiService : IModelService<TagDto>
{
    Task<IEnumerable<TagDto>> GetTagsForUserAsync(int userId);
}
