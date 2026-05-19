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

            // User to TodoLists (Owner) - Cascade delete
            _ = modelBuilder.Entity<TodoList>()
                .HasOne(tl => tl.Owner)
                .WithMany()
                .HasForeignKey(tl => tl.OwnerId)
                .OnDelete(DeleteBehavior.Cascade);

            // Many-to-many: Users and Shared TodoLists
            _ = modelBuilder.Entity<TodoList>()
                .HasMany(tl => tl.SharedUsers)
                .WithMany(u => u.SharedLists)
                .UsingEntity<Dictionary<string, object>>(
                    "SharedTodoLists",
                    j => j
                        .HasOne<User>()
                        .WithMany()
                        .HasForeignKey("UserId")
                        .OnDelete(DeleteBehavior.NoAction),
                    j => j
                        .HasOne<TodoList>()
                        .WithMany()
                        .HasForeignKey("TodoListId")
                        .OnDelete(DeleteBehavior.NoAction));

            // TaskItem to AssignedUser - NoAction to avoid second cascade path
            _ = modelBuilder.Entity<TaskItem>()
                .HasOne(t => t.AssignedUser)
                .WithMany(u => u.AssignedTasks)
                .HasForeignKey(t => t.AssignedUserId)
                .OnDelete(DeleteBehavior.NoAction);

            // Comment to TaskItem - Cascade
            _ = modelBuilder.Entity<Comment>()
                .HasOne(c => c.TaskItem)
                .WithMany(t => t.Comments)
                .HasForeignKey(c => c.TaskItemId)
                .OnDelete(DeleteBehavior.Cascade);

            // Comment to User - NoAction
            _ = modelBuilder.Entity<Comment>()
                .HasOne(c => c.User)
                .WithMany(u => u.Comments)
                .HasForeignKey(c => c.UserId)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
