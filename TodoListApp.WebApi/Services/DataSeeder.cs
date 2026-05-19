using Microsoft.EntityFrameworkCore;
using TodoListApp.WebApi.Entities;

namespace TodoListApp.WebApi.Services;

public class DataSeeder(TodoListDbContext db)
{
    public async Task SeedAsync()
    {
        // Ensure database is created and migrations are applied
        if ((await db.Database.GetPendingMigrationsAsync()).Any())
        {
            await db.Database.MigrateAsync();
        }

        // Only seed if no users exist (prevents duplicate data)
        if (!await db.Users.AnyAsync())
        {
            // Users
            var users = new[]
            {
                new User { Name = "John", Surname = "Doe", Login = "john.doe" },
                new User { Name = "Jane", Surname = "Smith", Login = "jane.smith" },
                new User { Name = "Bob", Surname = "Johnson", Login = "bob.johnson" },
            };
            await db.Users.AddRangeAsync(users);
            _ = await db.SaveChangesAsync();

            // TodoLists
            var todoLists = new[]
            {
                new TodoList { Title = "Work Tasks", Description = "Tasks related to work", OwnerId = users[0].Id },
                new TodoList { Title = "Personal", Description = "Personal errands", OwnerId = users[1].Id },
                new TodoList { Title = "Shopping", Description = "Shopping list", OwnerId = users[0].Id },
            };
            await db.TodoLists.AddRangeAsync(todoLists);
            _ = await db.SaveChangesAsync();

            // Tags
            var tags = new[]
            {
                new Tag { Name = "Urgent" },
                new Tag { Name = "Important" },
                new Tag { Name = "Low Priority" },
            };
            await db.Tags.AddRangeAsync(tags);
            _ = await db.SaveChangesAsync();

            // TaskItems
            var tasks = new[]
            {
                new TaskItem
                {
                    TodoListId = todoLists[0].Id,
                    Title = "Complete report",
                    Description = "Finish quarterly report",
                    Status = "In Progress",
                    DueDate = DateTime.UtcNow.AddDays(3),
                    AssignedUserId = users[1].Id,
                    CreatedAt = DateTime.UtcNow,
                },
                new TaskItem
                {
                    TodoListId = todoLists[0].Id,
                    Title = "Review code",
                    Description = "Review pull requests",
                    Status = "Pending",
                    DueDate = DateTime.UtcNow.AddDays(1),
                    AssignedUserId = users[2].Id,
                    CreatedAt = DateTime.UtcNow,
                },
                new TaskItem
                {
                    TodoListId = todoLists[1].Id,
                    Title = "Buy groceries",
                    Description = "Milk, eggs, bread",
                    Status = "Todo",
                    DueDate = DateTime.UtcNow.AddDays(2),
                    AssignedUserId = users[1].Id,
                    CreatedAt = DateTime.UtcNow,
                },
            };
            await db.TaskItems.AddRangeAsync(tasks);
            _ = await db.SaveChangesAsync();

            // Comments
            var comments = new[]
            {
                new Comment
                {
                    TaskItemId = tasks[0].Id,
                    UserId = users[0].Id,
                    Content = "Need this by Friday",
                    CreatedAt = DateTime.UtcNow,
                },
                new Comment
                {
                    TaskItemId = tasks[0].Id,
                    UserId = users[1].Id,
                    Content = "Almost done",
                    CreatedAt = DateTime.UtcNow,
                },
                new Comment
                {
                    TaskItemId = tasks[2].Id,
                    UserId = users[1].Id,
                    Content = "Don't forget organic milk",
                    CreatedAt = DateTime.UtcNow,
                },
            };

            await db.Comments.AddRangeAsync(comments);
            _ = await db.SaveChangesAsync();
        }
    }
}
