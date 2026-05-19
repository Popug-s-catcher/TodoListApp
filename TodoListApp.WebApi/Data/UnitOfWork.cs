using TodoListApp.WebApi.Data.Interfaces;
using TodoListApp.WebApi.Data.Repositories;

namespace TodoListApp.WebApi.Data;

public class UnitOfWork(TodoListDbContext context)
    : IUnitOfWork
{
    private readonly TodoListDbContext context = context;

    private ITodoListRepository? todoListRepository;

    public ITodoListRepository TodoListRepository
    {
        get
        {
            this.todoListRepository ??= new TodoListRepository(this.context);

            return this.todoListRepository;
        }
    }

    public async Task SaveAsync() => await this.context.SaveChangesAsync();
}
