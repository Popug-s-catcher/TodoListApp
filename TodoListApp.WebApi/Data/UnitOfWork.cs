using TodoListApp.WebApi.Data.Interfaces;
using TodoListApp.WebApi.Data.Repositories;

namespace TodoListApp.WebApi.Data;

public class UnitOfWork(TodoListDbContext context)
    : IUnitOfWork
{
    private readonly TodoListDbContext context = context;

    private ITodoListRepository? todoListRepository;

    private ITaskItemRepository? taskItemRepository;

    private ITagRepository? tagRepository;

    public ITodoListRepository TodoListRepository
    {
        get
        {
            this.todoListRepository ??= new TodoListRepository(this.context);

            return this.todoListRepository;
        }
    }

    public ITaskItemRepository TaskItemRepository
    {
        get
        {
            this.taskItemRepository ??= new TaskItemRepository(this.context);

            return this.taskItemRepository;
        }
    }

    public ITagRepository TagRepository
    {
        get
        {
            this.tagRepository ??= new TagRepository(this.context);

            return this.tagRepository;
        }
    }

    public async Task SaveAsync() => await this.context.SaveChangesAsync();
}
