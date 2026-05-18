using Microsoft.AspNetCore.Mvc;
using TodoListApp.WebApi.Interfaces;
using TodoListApp.WebApi.Models;

namespace TodoListApp.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TodoListController(ILogger<TodoListController> logger, ITodoListDatabaseService todoListService)
    : ControllerBase
{
    private readonly ILogger<TodoListController> logger = logger;
    private readonly ITodoListDatabaseService todoListService = todoListService;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<TodoListModel>>> GetAllAsync()
    {
        var lists = await this.todoListService.GetAllAsync();

        if (lists == null)
        {
            this.logger.LogInformation("No todo-lists were found :(");
            return this.NotFound();
        }

        this.logger.LogInformation("Found {ListCount} todo-lists", lists.Count());
        return this.Ok(lists);
    }
}
