using Microsoft.EntityFrameworkCore;
using TodoListApp.WebApi.Interfaces;
using TodoListApp.WebApi.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddDbContext<TodoListDbContext>(opts =>
{
    _ = opts.UseSqlServer(
    builder.Configuration["ConnectionStrings:TodoListConnectionSQLServer"]
    ?? "Server=(localdb)\\MSSQLLocalDB;Database=TodoListDb;MultipleActiveResultSets=true");
});

builder.Services.AddScoped<DataSeeder>();
builder.Services.AddScoped<ITodoListDatabaseService, TodoListDatabaseService>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    _ = app.UseSwagger();
    _ = app.UseSwaggerUI();
}

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var seeder = services.GetRequiredService<DataSeeder>();

    // Run the seeding logic
    await seeder.SeedAsync();
}

app.MapControllers();

await app.RunAsync();
