using Microsoft.EntityFrameworkCore;
using TodoListApp.WebApi.Entities;

namespace TodoListApp.WebApi.Services
{
    public class TodoListDbContext(DbContextOptions<TodoListDbContext> options)
        : DbContext(options)
    {
        public DbSet<User> Users => this.Set<User>();

        public DbSet<TaskItem> TaskItems => this.Set<TaskItem>();

        public DbSet<TodoList> TodoLists => this.Set<TodoList>();

        public DbSet<Tag> Tags => this.Set<Tag>();

        public DbSet<Comment> Comments => this.Set<Comment>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            _ = modelBuilder.Entity<TaskItem>()
                .Property(t => t.Status)
                .HasConversion<string>();
        }
    }
}
