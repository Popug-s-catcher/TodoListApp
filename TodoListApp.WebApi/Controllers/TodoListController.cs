using System.Collections;
using System.Reflection;
using Microsoft.AspNetCore.Mvc;
using TodoListApp.WebApi.Business.Interfaces;
using TodoListApp.WebApi.Data.Repositories;
using TodoListApp.WebApi.Models;

namespace TodoListApp.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TodoListController(ILogger<TodoListController> logger, ITodoListService todoListService)
    : ControllerBase
{
    private readonly ILogger<TodoListController> logger = logger;
    private readonly ITodoListService todoListService = todoListService;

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

    [HttpGet]
    [Route("{id:int}")]
    public async Task<ActionResult<TodoListModel>> GetProductByIdAsync(int id)
    {
        var todoList = await this.todoListService.GetByIdAsync(id);

        if (todoList == null)
        {
            this.logger.LogInformation("No todo-lists with id:{ID} were found :(", id);
            return this.NotFound();
        }

        this.logger.LogInformation("An instance of todo-list was found");
        return this.Ok(todoList);
    }

    [HttpPost]
    public async Task<ActionResult> CreateProductAsync(TodoListModel model)
    {
        try
        {
            var product = await this.todoListService.AddAsync(model);
            return this.Created("/api/product", product);
        }
        catch (Exception ex)
        {
            return this.BadRequest(ex.Message);
        }
    }

    [HttpPut]
    [Route("{id:int}")]
    public async Task<ActionResult> UpdateProductAsync(int id, TodoListModel model)
    {
        if (id != model.Id)
        {
            return this.BadRequest();
        }

        try
        {
            await this.todoListService.UpdateAsync(model);
            return this.NoContent();
        }
        catch (Exception ex)
        {
            return this.BadRequest(ex.Message);
        }
    }

    [HttpDelete]
    [Route("{id:int}")]
    public async Task<ActionResult> DeleteProductAsync(int id)
    {
        await this.todoListService.DeleteAsync(id);
        return this.NoContent();
    }
}
