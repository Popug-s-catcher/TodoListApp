using TodoListApp.WebApi.Entities;

namespace TodoListApp.WebApi.Data.Interfaces;

public interface ITagRepository : IRepository<Tag>
{
    Task<IEnumerable<Tag>> GetTagsForUserAsync(int userId);
}
