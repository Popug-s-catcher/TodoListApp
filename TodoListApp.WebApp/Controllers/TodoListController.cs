using System.Diagnostics;
using Mapster;
using Microsoft.AspNetCore.Mvc;
using TodoListApp.WebApi.Dto;
using TodoListApp.WebApp.Controllers.Validation;
using TodoListApp.WebApp.Services.Interfaces;
using TodoListApp.WebApp.ViewModels;

namespace TodoListApp.WebApp.Controllers;

[Route("TodoList")]
public class TodoListController(ILogger<HomeController> logger, ITodoListApiService todoListApiService,
    ITaskItemApiService taskItemApiService)
    : Controller
{
    private const string FormConst = "TodoListForm";
    private readonly ILogger<HomeController> logger = logger;
    private readonly ITodoListApiService todoListApiService = todoListApiService;
    private readonly ITaskItemApiService taskItemApiService = taskItemApiService;

    [HttpGet("")]
    [HttpGet("Index")]
    public IActionResult Index() => this.RedirectToAction("Index", "Home", new { view = "TodoLists" });

    [HttpGet("Details/{id:int}")]
    public async Task<IActionResult> TodoListDetails(int id)
    {
        if (!this.ModelState.IsValid)
        {
            return this.View();
        }

        try
        {
            var todoList = await this.todoListApiService.GetByIdAsync(id);

            var model = todoList.Adapt<TodoListDetailedViewModel>();

            model.Tasks =
                [];

            if (todoList.TasksIds != null)
            {
                foreach (var taskId in todoList.TasksIds)
                {
                    var task = await this.taskItemApiService.GetByIdAsync(taskId);
                    model.Tasks.Add(task.Adapt<TaskItemViewModel>());
                }
            }

            return this.View(model);
        }
        catch (Exception ex)
        {
            return WebAppExceptionHandler.HandleException(ex, this.logger, this, "Error", "Unable to load to-do list details.");
        }
    }

    [HttpGet("Create")]
    public IActionResult CreateTodoList() => this.View(FormConst, new TodoListDetailedViewModel());

    [HttpPost("Create")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateTodoList(TodoListDetailedViewModel model)
    {
        if (!this.ModelState.IsValid)
        {
            return this.View(FormConst, model);
        }

        try
        {
            // TODO TEMPORAL
            model.OwnerId = HomeController.UserId;

            await this.todoListApiService.AddAsync(model.Adapt<TodoListDto>());
            this.TempData["SuccessMessage"] = "To-do list created successfully.";
            return this.RedirectToAction(nameof(this.Index), new { view = FormConst });
        }
        catch (Exception ex)
        {
            return WebAppExceptionHandler.HandleException(ex, this.logger, this, FormConst, "Failed to create to-do list.");
        }
    }

    [HttpGet("Edit/{id}")]
    public async Task<IActionResult> EditTodoList(int id)
    {
        if (!this.ModelState.IsValid)
        {
            return this.View();
        }

        try
        {
            var todoList = await this.todoListApiService.GetByIdAsync(id);
            return this.View(FormConst, todoList.Adapt<TodoListDetailedViewModel>());
        }
        catch (Exception ex)
        {
            return WebAppExceptionHandler.HandleException(ex, this.logger, this, "Error", "Unable to load to-do list for editing.");
        }
    }

    [HttpPost("Edit/{id:int}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditTodoList(int id, TodoListDetailedViewModel model)
    {
        if (!this.ModelState.IsValid)
        {
            return this.View(FormConst, model);
        }

        try
        {
            // TODO TEMPORAL
            model.OwnerId = HomeController.UserId;

            await this.todoListApiService.UpdateAsync(id, model.Adapt<TodoListDto>());
            this.TempData["SuccessMessage"] = "To-do list updated successfully.";
            return this.RedirectToAction(nameof(this.Index), new { view = FormConst });
        }
        catch (Exception ex)
        {
            return WebAppExceptionHandler.HandleException(ex, this.logger, this, FormConst, "Failed to update to-do list.");
        }
    }

    [HttpPost("Delete/{id:int}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteTodoList(int id)
    {
        if (!this.ModelState.IsValid)
        {
            return this.View();
        }

        try
        {
            await this.todoListApiService.DeleteAsync(id);
            this.TempData["SuccessMessage"] = "To-do list deleted successfully.";
            return this.RedirectToAction(nameof(this.Index), new { view = FormConst });
        }
        catch (Exception ex)
        {
            return WebAppExceptionHandler.HandleException(ex, this.logger, this, "Error", "Failed to delete to-do list.");
        }
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return this.View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? this.HttpContext.TraceIdentifier });
    }
}
