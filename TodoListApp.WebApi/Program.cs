using Microsoft.EntityFrameworkCore;
using TodoListApp.WebApi.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<TodoListDbContext>(opts =>
{
    _ = opts.UseSqlServer(
    builder.Configuration["ConnectionStrings:TodoListConnectionSQLServer"]
    ?? "Server=(localdb)\\MSSQLLocalDB;Database=TodoListDb;MultipleActiveResultSets=true");
});

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    _ = app.UseSwagger();
    _ = app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

await app.RunAsync();
