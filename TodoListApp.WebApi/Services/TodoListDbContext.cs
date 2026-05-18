using Microsoft.EntityFrameworkCore;
using TodoListApp.WebApi.Entities;

namespace TodoListApp.WebApi.Services
{
    public class TodoListDbContext(DbContextOptions<TodoListDbContext> options)
        : DbContext(options)
    {
        public DbSet<TodoListEntity> Products => this.Set<TodoListEntity>();
    }
}
