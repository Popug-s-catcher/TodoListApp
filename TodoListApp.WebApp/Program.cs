using TodoListApp.WebApp.Services;
using TodoListApp.WebApp.Services.Implementations;
using TodoListApp.WebApp.Services.Interfaces;

var builder = WebApplication.CreateBuilder(new WebApplicationOptions
{
    Args = args,
    WebRootPath = "wwwto-do-list-front",
});

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddHttpClient("TodoApi", client =>
{
    // Specify for development/production
    client.BaseAddress = new Uri(
        uriString: builder.Configuration["ApiSettings:BaseUrl"]
        !);
    client.DefaultRequestHeaders.Add("Accept", "application/json");
});

// Mapper
builder.Services.AddSingleton<WebAppMappingConfig>();

builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();
builder.Services.AddScoped<ITodoListApiService, TodoListApiService>();
builder.Services.AddScoped<ITaskItemApiService, TaskItemApiService>();
builder.Services.AddScoped<ITagApiService, TagApiService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

if (app.Environment.IsProduction())
{
    app.UseExceptionHandler("/Error");
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

//app.MapControllerRoute(
//    name: "default",
//    pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapControllers();

app.MapDefaultControllerRoute();

await app.RunAsync();
