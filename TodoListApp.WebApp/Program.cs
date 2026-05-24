using TodoListApp.WebApp.Services;
using TodoListApp.WebApp.Services.Implementations;
using TodoListApp.WebApp.Services.Interfaces;

var builder = WebApplication.CreateBuilder(new WebApplicationOptions
{
    Args = args,
    WebRootPath = "wwwto-do-list-front",
});

builder.Services.AddControllersWithViews();

builder.Services.AddHttpClient("TodoApi", client =>
{
    client.BaseAddress = new Uri(
        uriString: builder.Configuration["ApiSettings:BaseUrl"]
        !);
    client.DefaultRequestHeaders.Add("Accept", "application/json");
});

builder.Services.AddSingleton<WebAppMappingConfig>();

builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();
builder.Services.AddScoped<ITodoListApiService, TodoListApiService>();
builder.Services.AddScoped<ITaskItemApiService, TaskItemApiService>();
builder.Services.AddScoped<ITagApiService, TagApiService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllers();

app.MapDefaultControllerRoute();

await app.RunAsync();
