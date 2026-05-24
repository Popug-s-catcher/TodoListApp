using TodoListApp.WebApp.Services.Interfaces;

namespace TodoListApp.WebApp.Services.Implementations;

public class CurrentUserService(IConfiguration configuration)
    : ICurrentUserService
{
    private readonly IConfiguration configuration = configuration;

    public int GetCurrentUserId()
    {
        return this.configuration.GetValue<int>("AppSettings:CurrentUserId");
    }
}
