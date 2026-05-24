using Mapster;
using Microsoft.AspNetCore.Mvc;
using TodoListApp.WebApi.Dto;
using TodoListApp.WebApp.Controllers.Validation;
using TodoListApp.WebApp.Services.Interfaces;
using TodoListApp.WebApp.ViewModels;

namespace TodoListApp.WebApp.Controllers;

[Route("TaskItem")]
public class TaskItemController(
    ILogger<TaskItemController> logger,
    ITaskItemApiService taskItemApiService,
    ICurrentUserService currentUserService,
    ITodoListApiService todoListApiService)
    : BaseController(currentUserService)
{
    private const string FormConst = "TaskItemForm";
    private const string SuccessMessage = "SuccessMessage";
    private const string Error = "Error";
    private readonly ILogger<TaskItemController> logger = logger;
    private readonly ITaskItemApiService taskItemApiService = taskItemApiService;

    [HttpGet("")]
    [HttpGet("Index")]
    public IActionResult Index() => this.RedirectToAction("Index", "Home", new { view = "taskItems" });

    [HttpGet("Details/{id:int}")]
    public async Task<IActionResult> GetTaskItemDetails(int id, string? returnUrl = null)
    {
        if (!this.ModelState.IsValid)
        {
            return this.View();
        }

        try
        {
            var taskItem = await this.taskItemApiService.GetByIdDetailedAsync(id);

            var model = taskItem.Adapt<TaskItemDetailedViewModel>();

            model.Tags =
                [];

            model.Comments =
                [];

            if (taskItem.Tags != null)
            {
                foreach (var tag in taskItem.Tags)
                {
                    model.Tags.Add(tag.Adapt<TagViewModel>());
                }
            }

            if (taskItem.Comments != null)
            {
                foreach (var comment in taskItem.Comments)
                {
                    model.Comments.Add(comment.Adapt<CommentViewModel>());
                }
            }

            this.ViewBag.ReturnUrl = returnUrl;
            return this.ViewWithUser("TaskDetails", model);
        }
        catch (Exception ex)
        {
            return WebAppExceptionHandler.HandleException(ex, this.logger, this, Error, "Unable to load task details.");
        }
    }

    [HttpGet("Create")]
    public IActionResult CreateTaskItem(int? todoListId, int? assignedUserId, string returnUrl = null!)
    {
        if (!this.ModelState.IsValid)
        {
            this.ViewBag.ReturnUrl = returnUrl;
            return this.View(FormConst);
        }

        var model = new TaskItemDetailedViewModel();
        if (todoListId.HasValue)
        {
            model.TodoListId = todoListId.Value;
        }

        if (assignedUserId.HasValue)
        {
            model.AssignedUserId = assignedUserId.Value;
        }

        return this.View(FormConst, model);
    }

    [HttpPost("Create")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateTaskItem(TaskItemDetailedViewModel model, string returnUrl = null!)
    {
        if (!this.ModelState.IsValid)
        {
            this.ViewBag.ReturnUrl = returnUrl;
            return this.View(FormConst, model);
        }

        try
        {
            model.CreatedAt = DateTime.Now;
            model.Status = TaskStatusExtensions.ToDisplayString(TaskStatus.NotStarted);

            await this.taskItemApiService.AddAsync(model.Adapt<TaskItemDto>());
            this.TempData[SuccessMessage] = "Task created successfully.";
            if (!string.IsNullOrEmpty(returnUrl) && this.Url.IsLocalUrl(returnUrl))
            {
                return this.Redirect(returnUrl);
            }

            return this.RedirectToAction("TodoListDetails", "TodoList", new { id = model.TodoListId });
        }
        catch (Exception ex)
        {
            this.logger.LogError(ex, "Detailed error during task creation: {Message}", ex.Message);
            return WebAppExceptionHandler.HandleFormException(ex, this.logger, this, FormConst, model, "Failed to create task.");
        }
    }

    [HttpGet("Edit/{id}")]
    public async Task<IActionResult> EditTaskItem(int id, string returnUrl = null!)
    {
        if (!this.ModelState.IsValid)
        {
            this.ViewBag.ReturnUrl = returnUrl;
            return this.View();
        }

        try
        {
            var taskItem = await this.taskItemApiService.GetByIdAsync(id);
            return this.View(FormConst, taskItem.Adapt<TaskItemDetailedViewModel>());
        }
        catch (Exception ex)
        {
            return WebAppExceptionHandler.HandleException(ex, this.logger, this, Error, "Unable to load task for editing.");
        }
    }

    [HttpPost("Edit/{id:int}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditTaskItem(int id, TaskItemDetailedViewModel model, string returnUrl = null!)
    {
        if (!this.ModelState.IsValid)
        {
            this.ViewBag.ReturnUrl = returnUrl;
            return this.View(FormConst, model);
        }

        try
        {
            await this.taskItemApiService.UpdateAsync(id, model.Adapt<TaskItemDto>());
            this.TempData[SuccessMessage] = "Task updated successfully.";
            if (!string.IsNullOrEmpty(returnUrl) && this.Url.IsLocalUrl(returnUrl))
            {
                return this.Redirect(returnUrl);
            }

            return this.RedirectToAction("Details", new { id });
        }
        catch (Exception ex)
        {
            return WebAppExceptionHandler.HandleFormException(ex, this.logger, this, FormConst, model, "Failed to update task.");
        }
    }

    [HttpPost("Delete/{id:int}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteTaskItem(int id, string returnUrl = null!)
    {
        if (!this.ModelState.IsValid)
        {
            return this.View();
        }

        try
        {
            await this.taskItemApiService.DeleteAsync(id);
            this.TempData[SuccessMessage] = "Task deleted successfully.";

            if (!string.IsNullOrEmpty(returnUrl) && this.Url.IsLocalUrl(returnUrl))
            {
                return this.Redirect(returnUrl);
            }

            var task = await this.taskItemApiService.GetByIdAsync(id);
            return this.RedirectToAction("TodoListDetails", "TodoList", new { id = task.TodoListId });
        }
        catch (Exception ex)
        {
            return WebAppExceptionHandler.HandleException(ex, this.logger, this, Error, "Failed to delete task.");
        }
    }

    [HttpPost("UpdateStatus")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateStatus(int id, string newStatus, string returnUrl = null!)
    {
        if (!this.ModelState.IsValid)
        {
            return this.View();
        }

        try
        {
            var taskDto = await this.taskItemApiService.GetByIdAsync(id);
            if (taskDto == null)
            {
                this.TempData["ErrorMessage"] = "Task not found.";
                return this.RedirectToLocal(returnUrl);
            }

            taskDto.Status = newStatus;
            await this.taskItemApiService.UpdateAsync(id, taskDto);

            this.TempData[SuccessMessage] = "Status updated successfully.";
        }
        catch (Exception ex)
        {
            this.logger.LogError(ex, "Failed to update status for task {TaskId}", id);
            return WebAppExceptionHandler.HandleException(ex, this.logger, this, Error, "Failed to update status.");
        }

        return this.RedirectToLocal(returnUrl);
    }

    private IActionResult RedirectToLocal(string returnUrl)
    {
        if (!string.IsNullOrEmpty(returnUrl) && this.Url.IsLocalUrl(returnUrl))
        {
            return this.Redirect(returnUrl);
        }
        else
        {
            return this.RedirectToAction("Index", "Home", new { view = "AssignedTasks" });
        }
    }

    private async Task<bool> IsCurrentUserOwnerOfTaskAsync(int taskId)
    {
        var task = await this.taskItemApiService.GetByIdAsync(taskId);
        if (task == null)
        {
            return false;
        }

        var todoList = await todoListApiService.GetByIdAsync(task.TodoListId);
        return todoList?.OwnerId == this.currentUserService.GetCurrentUserId();
    }
}
