using Microsoft.EntityFrameworkCore;
using TodoListApp.WebApi.Entities;

namespace TodoListApp.WebApi.Data;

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
            await db.SaveChangesAsync();

            // TodoLists
            var todoLists = new[]
            {
                new TodoList { Title = "Work Tasks", Description = "Tasks related to work", OwnerId = users[0].Id },
                new TodoList { Title = "Personal", Description = "Personal errands", OwnerId = users[1].Id },
                new TodoList { Title = "Shopping", Description = "Shopping list", OwnerId = users[0].Id },
            };
            await db.TodoLists.AddRangeAsync(todoLists);
            await db.SaveChangesAsync();

            // Tags
            var tags = new[]
            {
                new Tag { Name = "Urgent" },
                new Tag { Name = "Important" },
                new Tag { Name = "Low Priority" },
            };
            await db.Tags.AddRangeAsync(tags);
            await db.SaveChangesAsync();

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
                    Status = "NotStarted",
                    DueDate = DateTime.UtcNow.AddDays(1),
                    AssignedUserId = users[2].Id,
                    CreatedAt = DateTime.UtcNow,
                },
                new TaskItem
                {
                    TodoListId = todoLists[1].Id,
                    Title = "Buy groceries",
                    Description = "Milk, eggs, bread",
                    Status = "Completed",
                    DueDate = DateTime.UtcNow.AddDays(2),
                    AssignedUserId = users[1].Id,
                    CreatedAt = DateTime.UtcNow,
                },
            };
            await db.TaskItems.AddRangeAsync(tasks);
            await db.SaveChangesAsync();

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
            await db.SaveChangesAsync();

            // TodoList.Tasks
            foreach (var task in tasks)
            {
                var parentList = todoLists.FirstOrDefault(l => l.Id == task.TodoListId);
                parentList?.Tasks.Add(task);
            }

            // TaskItem.Tags & Tag.RelatedTasks
            tasks[0].Tags.Add(tags[0]);
            tasks[1].Tags.Add(tags[1]);
            tasks[2].Tags.Add(tags[2]);

            // Tasks to Tag.RelatedTasks
            tags[0].RelatedTasks.Add(tasks[0]);
            tags[1].RelatedTasks.Add(tasks[1]);
            tags[2].RelatedTasks.Add(tasks[2]);

            // User.AssignedTasks
            users[1].AssignedTasks.Add(tasks[0]);
            users[2].AssignedTasks.Add(tasks[1]);
            users[1].AssignedTasks.Add(tasks[2]);

            // User.Comments
            users[0].Comments.Add(comments[0]);
            users[1].Comments.Add(comments[1]);
            users[1].Comments.Add(comments[2]);

            foreach (var task in tasks)
            {
                var list = todoLists.First(l => l.Id == task.TodoListId);
                var assignedUser = users.First(u => u.Id == task.AssignedUserId);

                // Avoid duplicate sharing (the owner already has access implicitly, but we may still add them if needed)
                if (!list.SharedUsers.Contains(assignedUser))
                {
                    list.SharedUsers.Add(assignedUser);
                }

                // Also maintain the inverse side (User.SharedLists)
                if (!assignedUser.SharedLists.Contains(list))
                {
                    assignedUser.SharedLists.Add(list);
                }
            }

            await db.SaveChangesAsync();
        }
    }
}
