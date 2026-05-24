using System.Diagnostics;
using System.Globalization;
using Mapster;
using Microsoft.AspNetCore.Mvc;
using TodoListApp.WebApi.Dto;
using TodoListApp.WebApp.Controllers.Validation;
using TodoListApp.WebApp.Services.Interfaces;
using TodoListApp.WebApp.ViewModels;

namespace TodoListApp.WebApp.Controllers;

[Route("TodoList")]
public class TodoListController(
    ILogger<TodoListController> logger,
    ITodoListApiService todoListApiService,
    ITaskItemApiService taskItemApiService,
    ICurrentUserService currentUserService)
    : BaseController(currentUserService)
{
    private const string FormConst = "TodoListForm";
    private readonly ILogger<TodoListController> logger = logger;
    private readonly ITodoListApiService todoListApiService = todoListApiService;
    private readonly ITaskItemApiService taskItemApiService = taskItemApiService;

    [HttpGet("")]
    [HttpGet("Index")]
    public IActionResult Index() => this.RedirectToAction("Index", "Home", new { view = "TodoLists" });

    [HttpGet("Details/{id:int}")]
    public async Task<IActionResult> TodoListDetails(
        int id,
        string? returnUrl,
        string? searchCriterion = null,
        string? searchValue = null)
    {
        if (!this.ModelState.IsValid)
        {
            return this.View();
        }

        try
        {
            TodoListDetailedViewModel model;
            if (!string.IsNullOrEmpty(searchValue) && !string.IsNullOrEmpty(searchCriterion))
            {
                // Use search API for tasks inside this to-do list
                var searchModel = new SearchDto();
                switch (searchCriterion)
                {
                    case "Title":
                        searchModel.Title = searchValue;
                        break;
                    case "CreatedAt":
                        if (DateTime.TryParse(searchValue, CultureInfo.InvariantCulture, out var created))
                        {
                            searchModel.CreatedAt = created;
                        }

                        break;
                    case "DueDate":
                        if (DateTime.TryParse(searchValue, CultureInfo.InvariantCulture, out var due))
                        {
                            searchModel.DueDate = due;
                        }

                        break;
                    default:
                        break;
                }

                var taskDtos = await this.taskItemApiService.SearchByTodoListAsync(id, searchModel);
                model = (await this.todoListApiService.GetByIdDetailedAsync(id)).Adapt<TodoListDetailedViewModel>();
                model.Tasks = taskDtos.Adapt<List<TaskItemViewModel>>();
            }
            else
            {
                // No search – get full to-do list with all tasks
                var todoList = await this.todoListApiService.GetByIdDetailedAsync(id);
                model = todoList.Adapt<TodoListDetailedViewModel>();
                model.Tasks = todoList.Tasks?.Adapt<List<TaskItemViewModel>>() ??
                    [];
            }

            this.ViewBag.ReturnUrl = returnUrl;

            return this.ViewWithUser(model);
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
            model.OwnerId = this.currentUserService.GetCurrentUserId();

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
            model.OwnerId = this.currentUserService.GetCurrentUserId();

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
