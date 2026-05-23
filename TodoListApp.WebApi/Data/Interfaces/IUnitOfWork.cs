namespace TodoListApp.WebApi.Data.Interfaces;

public interface IUnitOfWork
{
    ITodoListRepository TodoListRepository { get; }

    ITaskItemRepository TaskItemRepository { get; }

    ITagRepository TagRepository { get; }

    Task SaveAsync();
}
