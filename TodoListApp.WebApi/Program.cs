using Microsoft.EntityFrameworkCore;
using TodoListApp.WebApi.Business.Interfaces;
using TodoListApp.WebApi.Business.Services;
using TodoListApp.WebApi.Data;
using TodoListApp.WebApi.Data.Interfaces;

var builder = WebApplication.CreateBuilder(new WebApplicationOptions
{
    Args = args,
    WebRootPath = "wwwto-do-list-back",
});

builder.Services.AddDbContext<TodoListDbContext>(opts =>
{
    //opts.UseSqlServer(
    //builder.Configuration["ConnectionStrings:TodoListConnectionSQLServer"]
    //?? "Server=(localdb)\\MSSQLLocalDB;Database=TodoListDb;MultipleActiveResultSets=true");

    opts.UseSqlite(
    builder.Configuration["ConnectionStrings:TodoListConnectionSQLite"]
    ?? "Data Source=todolist.db");
});

builder.Services.AddScoped<DataSeeder>();
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

builder.Services.AddSingleton<WebApiMappingConfig>();

builder.Services.AddScoped<ITodoListService, TodoListService>();
builder.Services.AddScoped<ITaskItemService, TaskItemService>();
builder.Services.AddScoped<ITagService, TagService>();

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var seeder = services.GetRequiredService<DataSeeder>();

    await seeder.SeedAsync();
}

app.MapControllers();

await app.RunAsync();
