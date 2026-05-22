using Mapster;
using Microsoft.AspNetCore.Mvc;
using TodoListApp.WebApi.Business.Interfaces;
using TodoListApp.WebApi.Dto;
using TodoListApp.WebApp.WebApiModels;

namespace TodoListApp.WebApi.Client.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TodoListController(ILogger<TodoListController> logger, ITodoListService todoListService)
    : ControllerBase
{
    private readonly ILogger<TodoListController> logger = logger;
    private readonly ITodoListService todoListService = todoListService;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<TodoListWebApiModel>>> GetAllAsync()
    {
        var listsDto = await this.todoListService.GetAllAsync();

        if (listsDto == null)
        {
            this.logger.LogWarning("No todo-lists were found :(");
            return this.NotFound();
        }

        var listsWebApi = listsDto.Adapt<IEnumerable<TodoListWebApiModel>>();

        this.logger.LogInformation("Found {ListCount} todo-lists", listsWebApi.Count());
        return this.Ok(listsWebApi);
    }

    [HttpGet]
    [Route("user-lists/{userId:int}")]
    public async Task<ActionResult<IEnumerable<TodoListWebApiModel>>> GetAllUserListAsync(int userId)
    {
        var listsDto = await this.todoListService.GetAllUserListAsync(userId);

        if (listsDto == null)
        {
            this.logger.LogWarning("No user's (UserId:{Id}) to-do-lists were found :(", userId);
            return this.NotFound();
        }

        var listsWebApi = listsDto.Adapt<IEnumerable<TodoListWebApiModel>>();

        this.logger.LogInformation("Found {ListCount} to-do-lists related to user with an ID {Id}", listsWebApi.Count(), userId);
        return this.Ok(listsWebApi);
    }

    [HttpGet]
    [Route("{id:int}")]
    public async Task<ActionResult<TodoListWebApiModel>> GetByIdAsync(int id)
    {
        var listDto = await this.todoListService.GetByIdAsync(id);

        if (listDto == null)
        {
            this.logger.LogWarning("No to-do-lists with id:{ID} were found :(", id);
            return this.NotFound();
        }

        var listWebApi = listDto.Adapt<TodoListWebApiModel>();

        this.logger.LogInformation("An instance of to-do-list with id:{Id} was found", listWebApi.Id);
        return this.Ok(listWebApi);
    }

    [HttpGet]
    [Route("detailed/{id:int}")]
    public async Task<ActionResult<TodoListWebApiModel>> GetByIdDetailedAsync(int id)
    {
        var listDto = await this.todoListService.GetByIdDetailedAsync(id);

        if (listDto == null)
        {
            this.logger.LogWarning("No to-do-lists with id:{ID} were found :(", id);
            return this.NotFound();
        }

        var listWebApi = listDto.Adapt<TodoListWebApiModel>();

        this.logger.LogInformation("An instance of to-do-list with id:{Id} was found", listWebApi.Id);
        return this.Ok(listWebApi);
    }

    [HttpPost]
    public async Task<IActionResult> CreateTodoListAsync(TodoListWebApiModel model)
    {
        try
        {
            var listDto = model.Adapt<TodoListDto>();
            var listRespose = await this.todoListService.AddAsync(listDto);

            this.logger.LogDebug("Successfully appended new to-do list with an id:{Id}", listRespose.Id);
            return this.Created("/api/todolist", listRespose);
        }
        catch (Exception ex)
        {
            return ExceptionHandler.HandleException(ex, this.logger);
        }
    }

    [HttpPut]
    [Route("{id:int}")]
    public async Task<IActionResult> UpdateTodoListAsync(int id, TodoListWebApiModel model)
    {
        if (id != model.Id)
        {
            return this.BadRequest();
        }

        try
        {
            var listDto = model.Adapt<TodoListDto>();
            await this.todoListService.UpdateAsync(listDto);

            this.logger.LogDebug("To-do list with an id:{Id} was updated", listDto.Id);
            return this.NoContent();
        }
        catch (Exception ex)
        {
            return ExceptionHandler.HandleException(ex, this.logger);
        }
    }

    [HttpDelete]
    [Route("{id:int}")]
    public async Task<ActionResult> DeleteTodoListAsync(int id)
    {
        await this.todoListService.DeleteAsync(id);
        return this.NoContent();
    }
}
