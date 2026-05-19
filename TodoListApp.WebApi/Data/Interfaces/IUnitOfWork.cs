namespace TodoListApp.WebApi.Data.Interfaces;

public interface IUnitOfWork
{
    ITodoListRepository TodoListRepository { get; }

    Task SaveAsync();
}
