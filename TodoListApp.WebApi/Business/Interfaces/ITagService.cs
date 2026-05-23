using TodoListApp.WebApi.Dto;

namespace TodoListApp.WebApi.Business.Interfaces;

public interface ITagService : IModelService<TagDto>
{
    Task<IEnumerable<TagDto>> GetTagsForUserAsync(int userId);
}
