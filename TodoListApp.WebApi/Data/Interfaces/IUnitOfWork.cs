namespace TodoListApp.WebApi.Data.Interfaces;

public interface IUnitOfWork
{
    ITodoListRepository TodoListRepository { get; }

    ITaskItemRepository TaskItemRepository { get; }

    Task SaveAsync();
}
