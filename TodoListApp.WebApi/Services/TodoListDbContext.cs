using Microsoft.EntityFrameworkCore;

namespace TodoListApp.WebApi.Services
{
    public class TodoListDbContext(DbContextOptions<TodoListDbContext> options)
        : DbContext(options)
    {
    }
}
