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
            var users = new[]
            {
                new User { Name = "John", Surname = "Doe", Login = "john.doe" },
                new User { Name = "Jane", Surname = "Smith", Login = "jane.smith" },
                new User { Name = "Bob", Surname = "Johnson", Login = "bob.johnson" },
                new User { Name = "Alice", Surname = "Brown", Login = "alice.brown" },
                new User { Name = "Charlie", Surname = "Davis", Login = "charlie.davis" },
                new User { Name = "Diana", Surname = "Wilson", Login = "diana.wilson" },
                new User { Name = "Eve", Surname = "Martinez", Login = "eve.martinez" },
                new User { Name = "Frank", Surname = "Garcia", Login = "frank.garcia" },
            };
            await db.Users.AddRangeAsync(users);
            await db.SaveChangesAsync();

            var todoLists = new[]
            {
                new TodoList { Title = "Work Tasks", Description = "Tasks related to work", OwnerId = users[0].Id },
                new TodoList { Title = "Personal", Description = "Personal errands", OwnerId = users[1].Id },
                new TodoList { Title = "Shopping", Description = "Shopping list", OwnerId = users[0].Id },
                new TodoList { Title = "Fitness Goals", Description = "Workout and diet plans", OwnerId = users[2].Id },
                new TodoList { Title = "Learning", Description = "Courses and books", OwnerId = users[3].Id },
                new TodoList { Title = "Home Improvement", Description = "DIY projects", OwnerId = users[4].Id },
                new TodoList { Title = "Travel Planning", Description = "Upcoming trips", OwnerId = users[5].Id },
                new TodoList { Title = "Team Backlog", Description = "Sprint tasks", OwnerId = users[0].Id },
            };
            await db.TodoLists.AddRangeAsync(todoLists);
            await db.SaveChangesAsync();

            var tags = new[]
            {
                new Tag { Name = "Urgent" },
                new Tag { Name = "Important" },
                new Tag { Name = "Low Priority" },
                new Tag { Name = "Backend" },
                new Tag { Name = "Frontend" },
                new Tag { Name = "Bug" },
                new Tag { Name = "Feature" },
                new Tag { Name = "Health" },
                new Tag { Name = "Finance" },
                new Tag { Name = "Education" },
            };
            await db.Tags.AddRangeAsync(tags);
            await db.SaveChangesAsync();

            var tasks = new[]
            {
                new TaskItem
                {
                    TodoListId = todoLists[0].Id,
                    Title = "Complete quarterly report",
                    Description = "Collect data and write summary",
                    Status = "In Progress",
                    DueDate = DateTime.UtcNow.AddDays(3),
                    AssignedUserId = users[1].Id,
                    CreatedAt = DateTime.UtcNow,
                },
                new TaskItem
                {
                    TodoListId = todoLists[0].Id,
                    Title = "Review pull requests",
                    Description = "Review #42 and #43",
                    Status = "NotStarted",
                    DueDate = DateTime.UtcNow.AddDays(1),
                    AssignedUserId = users[2].Id,
                    CreatedAt = DateTime.UtcNow,
                },
                new TaskItem
                {
                    TodoListId = todoLists[0].Id,
                    Title = "Fix login bug",
                    Description = "Token expiration issue",
                    Status = "Completed",
                    DueDate = DateTime.UtcNow.AddDays(-2),
                    AssignedUserId = users[1].Id,
                    CreatedAt = DateTime.UtcNow.AddDays(-5),
                },
                new TaskItem
                {
                    TodoListId = todoLists[1].Id,
                    Title = "Buy groceries",
                    Description = "Milk, eggs, bread, vegetables",
                    Status = "Completed",
                    DueDate = DateTime.UtcNow.AddDays(2),
                    AssignedUserId = users[1].Id,
                    CreatedAt = DateTime.UtcNow.AddDays(-1),
                },
                new TaskItem
                {
                    TodoListId = todoLists[1].Id,
                    Title = "Call plumber",
                    Description = "Fix leaking faucet",
                    Status = "In Progress",
                    DueDate = DateTime.UtcNow.AddDays(5),
                    AssignedUserId = users[1].Id,
                    CreatedAt = DateTime.UtcNow,
                },
                new TaskItem
                {
                    TodoListId = todoLists[2].Id,
                    Title = "Buy new laptop",
                    Description = "Look for deals on Dell XPS",
                    Status = "NotStarted",
                    DueDate = DateTime.UtcNow.AddDays(10),
                    AssignedUserId = users[0].Id,
                    CreatedAt = DateTime.UtcNow,
                },
                new TaskItem
                {
                    TodoListId = todoLists[3].Id,
                    Title = "Morning run 5km",
                    Description = "Three times a week",
                    Status = "In Progress",
                    DueDate = DateTime.UtcNow.AddDays(30),
                    AssignedUserId = users[2].Id,
                    CreatedAt = DateTime.UtcNow,
                },
                new TaskItem
                {
                    TodoListId = todoLists[3].Id,
                    Title = "Meal prep Sunday",
                    Description = "Cook healthy lunches for week",
                    Status = "NotStarted",
                    DueDate = DateTime.UtcNow.AddDays(6),
                    AssignedUserId = users[2].Id,
                    CreatedAt = DateTime.UtcNow,
                },
                new TaskItem
                {
                    TodoListId = todoLists[4].Id,
                    Title = "Finish ASP.NET Core course",
                    Description = "Last module: deployment",
                    Status = "In Progress",
                    DueDate = DateTime.UtcNow.AddDays(14),
                    AssignedUserId = users[3].Id,
                    CreatedAt = DateTime.UtcNow,
                },
                new TaskItem
                {
                    TodoListId = todoLists[5].Id,
                    Title = "Paint living room",
                    Description = "Choose color and buy paint",
                    Status = "NotStarted",
                    DueDate = DateTime.UtcNow.AddDays(21),
                    AssignedUserId = users[4].Id,
                    CreatedAt = DateTime.UtcNow,
                },
                new TaskItem
                {
                    TodoListId = todoLists[6].Id,
                    Title = "Book flights to Paris",
                    Description = "Check for best prices",
                    Status = "In Progress",
                    DueDate = DateTime.UtcNow.AddDays(7),
                    AssignedUserId = users[5].Id,
                    CreatedAt = DateTime.UtcNow,
                },
                new TaskItem
                {
                    TodoListId = todoLists[7].Id,
                    Title = "Implement API rate limiting",
                    Description = "Use middleware",
                    Status = "NotStarted",
                    DueDate = DateTime.UtcNow.AddDays(5),
                    AssignedUserId = users[6].Id,
                    CreatedAt = DateTime.UtcNow,
                },
                new TaskItem
                {
                    TodoListId = todoLists[7].Id,
                    Title = "Write unit tests for TaskService",
                    Description = "Cover edge cases",
                    Status = "Completed",
                    DueDate = DateTime.UtcNow.AddDays(-1),
                    AssignedUserId = users[7].Id,
                    CreatedAt = DateTime.UtcNow.AddDays(-3),
                },
            };
            await db.TaskItems.AddRangeAsync(tasks);
            await db.SaveChangesAsync();

            var comments = new[]
            {
                new Comment
                {
                    TaskItemId = tasks[0].Id,
                    UserId = users[0].Id,
                    Content = "Need this by Friday, client is waiting",
                    CreatedAt = DateTime.UtcNow,
                },
                new Comment
                {
                    TaskItemId = tasks[0].Id,
                    UserId = users[1].Id,
                    Content = "Almost done, just need to format charts",
                    CreatedAt = DateTime.UtcNow.AddHours(2),
                },
                new Comment
                {
                    TaskItemId = tasks[2].Id,
                    UserId = users[0].Id,
                    Content = "Great job fixing the bug!",
                    CreatedAt = DateTime.UtcNow.AddDays(-3),
                },
                new Comment
                {
                    TaskItemId = tasks[3].Id,
                    UserId = users[1].Id,
                    Content = "Don't forget organic milk",
                    CreatedAt = DateTime.UtcNow.AddDays(-1),
                },
                new Comment
                {
                    TaskItemId = tasks[7].Id,
                    UserId = users[2].Id,
                    Content = "I'll join you for the run on Tuesday",
                    CreatedAt = DateTime.UtcNow,
                },
                new Comment
                {
                    TaskItemId = tasks[9].Id,
                    UserId = users[3].Id,
                    Content = "Check Udemy for discount",
                    CreatedAt = DateTime.UtcNow.AddHours(5),
                },
                new Comment
                {
                    TaskItemId = tasks[11].Id,
                    UserId = users[5].Id,
                    Content = "Don't forget travel insurance",
                    CreatedAt = DateTime.UtcNow.AddDays(1),
                },
                new Comment
                {
                    TaskItemId = tasks[12].Id,
                    UserId = users[0].Id,
                    Content = "Let's discuss rate limits in daily standup",
                    CreatedAt = DateTime.UtcNow,
                },
            };
            await db.Comments.AddRangeAsync(comments);
            await db.SaveChangesAsync();

            tasks[0].Tags.Add(tags[0]);
            tasks[0].Tags.Add(tags[1]);
            tasks[1].Tags.Add(tags[5]);
            tasks[2].Tags.Add(tags[5]);
            tasks[2].Tags.Add(tags[6]);
            tasks[3].Tags.Add(tags[2]);
            tasks[4].Tags.Add(tags[0]);
            tasks[5].Tags.Add(tags[9]);
            tasks[6].Tags.Add(tags[7]);
            tasks[7].Tags.Add(tags[7]);
            tasks[8].Tags.Add(tags[9]);
            tasks[9].Tags.Add(tags[2]);
            tasks[10].Tags.Add(tags[1]);
            tasks[11].Tags.Add(tags[3]);
            tasks[12].Tags.Add(tags[4]);
            tasks[12].Tags.Add(tags[6]);

            tags[0].RelatedTasks.Add(tasks[0]);
            tags[0].RelatedTasks.Add(tasks[4]);
            tags[1].RelatedTasks.Add(tasks[0]);
            tags[1].RelatedTasks.Add(tasks[10]);
            tags[2].RelatedTasks.Add(tasks[3]);
            tags[2].RelatedTasks.Add(tasks[9]);
            tags[3].RelatedTasks.Add(tasks[11]);
            tags[4].RelatedTasks.Add(tasks[12]);
            tags[5].RelatedTasks.Add(tasks[1]);
            tags[5].RelatedTasks.Add(tasks[2]);
            tags[6].RelatedTasks.Add(tasks[2]);
            tags[6].RelatedTasks.Add(tasks[12]);
            tags[7].RelatedTasks.Add(tasks[6]);
            tags[7].RelatedTasks.Add(tasks[7]);
            tags[8].RelatedTasks.Add(tasks[8]);
            tags[9].RelatedTasks.Add(tasks[5]);

            todoLists[0].SharedUsers.Add(users[2]);
            todoLists[0].SharedUsers.Add(users[3]);
            users[2].SharedLists.Add(todoLists[0]);
            users[3].SharedLists.Add(todoLists[0]);

            todoLists[1].SharedUsers.Add(users[0]);
            todoLists[1].SharedUsers.Add(users[4]);
            users[0].SharedLists.Add(todoLists[1]);
            users[4].SharedLists.Add(todoLists[1]);

            todoLists[3].SharedUsers.Add(users[1]);
            todoLists[3].SharedUsers.Add(users[5]);
            users[1].SharedLists.Add(todoLists[3]);
            users[5].SharedLists.Add(todoLists[3]);

            todoLists[4].SharedUsers.Add(users[6]);
            todoLists[4].SharedUsers.Add(users[7]);
            users[6].SharedLists.Add(todoLists[4]);
            users[7].SharedLists.Add(todoLists[4]);

            foreach (var user in users)
            {
                if (!todoLists[7].SharedUsers.Contains(user))
                {
                    todoLists[7].SharedUsers.Add(user);
                    user.SharedLists.Add(todoLists[7]);
                }
            }

            await db.SaveChangesAsync();
        }
    }
}
