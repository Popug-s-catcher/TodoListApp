using System.Diagnostics;
using Mapster;
using Microsoft.AspNetCore.Mvc;
using TodoListApp.WebApi.Dto;
using TodoListApp.WebApp.Models;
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

    public IActionResult Index()
    {
        return this.View();
    }

    // TodoList CRUD
    [HttpGet]
    [Route("Details")]
    public async Task<IActionResult> TodoListDetails(int id)
    {
        if (!this.ModelState.IsValid)
        {
            return this.View();
        }

        var todoList = await this.todoListApiService.GetByIdAsync(id);

        var model = todoList.Adapt<TodoListDetailedViewModel>();

#pragma warning disable IDE0028 // Simplify collection initialization
        model.Tasks = new List<TaskItemViewModel>();
#pragma warning restore IDE0028 // Simplify collection initialization

        foreach (var taskId in todoList.TasksIds!)
        {
            var task = await this.taskItemApiService.GetByIdAsync(taskId);

            model.Tasks.Add(task.Adapt<TaskItemViewModel>());
        }

        return this.View(model);
    }

    public IActionResult CreateTodoList() => this.View(FormConst, new TodoListDetailedViewModel());

    [HttpPost]
    [Route("Create")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateTodoList(TodoListDetailedViewModel model)
    {
        if (!this.ModelState.IsValid)
        {
            return this.View(FormConst, model);
        }

        await this.todoListApiService.AddAsync(model.Adapt<TodoListDto>());
        return this.RedirectToAction(nameof(this.Index), new { view = FormConst });
    }

    public async Task<IActionResult> EditTodoList(int id)
    {
        if (!this.ModelState.IsValid)
        {
            return this.View();
        }

        var todoList = await this.todoListApiService.GetByIdAsync(id);
        return this.View(FormConst, todoList.Adapt<TodoListDetailedViewModel>());
    }

    [HttpPost]
    [Route("Edit")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditTodoList(int id, TodoListDetailedViewModel model)
    {
        if (!this.ModelState.IsValid)
        {
            return this.View(FormConst, model);
        }

        await this.todoListApiService.UpdateAsync(id, model.Adapt<TodoListDto>());
        return this.RedirectToAction(nameof(this.Index), new { view = FormConst });
    }

    [HttpPost]
    [Route("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteTodoList(int id)
    {
        if (!this.ModelState.IsValid)
        {
            return this.View();
        }

        await this.todoListApiService.DeleteAsync(id);
        return this.RedirectToAction(nameof(this.Index), new { view = FormConst });
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return this.View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? this.HttpContext.TraceIdentifier });
    }
}
