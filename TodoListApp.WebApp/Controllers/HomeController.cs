using System.Globalization;
using Mapster;
using Microsoft.AspNetCore.Mvc;
using TodoListApp.WebApi.Dto;
using TodoListApp.WebApp.Services.Interfaces;
using TodoListApp.WebApp.ViewModels;

namespace TodoListApp.WebApp.Controllers;

[Route("/")]
[Route("Home")]
public class HomeController(
    ITodoListApiService todoListApiService,
    ITaskItemApiService taskService,
    ITagApiService tagService,
    ICurrentUserService currentUserService)
    : BaseController(currentUserService)
{
    private readonly ITodoListApiService todoListApiService = todoListApiService;
    private readonly ITaskItemApiService taskApiService = taskService;
    private readonly ITagApiService tagApiService = tagService;

    [Route("")]
    [Route("Index")]
    public async Task<IActionResult> Index(
        string view = "TodoLists",
        string searchTerm = null!,
        string? statusFilter = null,
        string? sortingField = null,
        string? searchCriterion = null,
        string? searchValue = null)
    {
        var model = new DashboardViewModel
        {
            CurrentView = view,
            SearchTerm = searchTerm,
        };

        switch (view)
        {
            case "TodoLists":

                await this.PopulateTodoListsAsync(model, searchTerm);

                break;
            case "AssignedTasks":

                await this.PopulateAssignedTasksAsync(model, statusFilter, sortingField, searchCriterion, searchValue);

                break;
            case "Tags":

                await this.PopulateTagsAsync(model);

                break;
            default:
                break;
        }

        this.ViewBag.CurrentStatusFilter = statusFilter;
        this.ViewBag.CurrentSortingField = sortingField;
        this.ViewBag.CurrentUserId = this.currentUserService.GetCurrentUserId();

        return this.ViewWithUser(model);
    }

    private static IEnumerable<TaskItemDto> FilterTasksByStatus(IEnumerable<TaskItemDto> tasks, string? statusFilter)
    {
        if (string.IsNullOrEmpty(statusFilter))
        {
            return tasks;
        }

        if (statusFilter.Equals(TaskStatusExtensions.Active, StringComparison.OrdinalIgnoreCase))
        {
            return tasks.Where(t => t.Status != TaskStatusExtensions.Completed);
        }

        if (statusFilter != "All")
        {
            return tasks.Where(t => t.Status == statusFilter);
        }

        return tasks;
    }

    private static IEnumerable<TaskItemDto> ApplySorting(IEnumerable<TaskItemDto> tasks, string? sortingField)
    {
        if (string.IsNullOrEmpty(sortingField))
        {
            return tasks.OrderBy(t => t.CreatedAt);
        }

        return sortingField switch
        {
            "Title" => tasks.OrderBy(t => t.Title),
            "DueDate" => tasks.OrderBy(t => t.DueDate),
            _ => tasks.OrderBy(t => t.CreatedAt)
        };
    }

    private async Task PopulateTodoListsAsync(DashboardViewModel model, string? searchTerm)
    {
        var userId = this.currentUserService.GetCurrentUserId();

        var todoLists = await this.todoListApiService.GetAllUserListAsync(userId);
        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            todoLists = todoLists.Where(t => t.Title.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                                            (t.Description?.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ?? false));
        }

        model.TodoLists = todoLists.Adapt<List<TodoListViewModel>>();
    }

    private async Task PopulateTagsAsync(DashboardViewModel model)
    {
        var tags = await this.tagApiService.GetTagsForUserAsync(this.currentUserService.GetCurrentUserId());

        model.Tags = tags.Adapt<List<TagViewModel>>();
    }

    private async Task PopulateAssignedTasksAsync(
        DashboardViewModel model,
        string? statusFilter,
        string? sortingField,
        string? searchCriterion,
        string? searchValue)
    {
        IEnumerable<TaskItemDto> tasks;

        if (!string.IsNullOrEmpty(searchValue) && !string.IsNullOrEmpty(searchCriterion))
        {
            tasks = await this.SearchTasksAsync(this.currentUserService.GetCurrentUserId(), searchCriterion, searchValue);
            tasks = FilterTasksByStatus(tasks, statusFilter);
            tasks = ApplySorting(tasks, sortingField);
        }
        else
        {
            var effectiveStatusFilter = string.IsNullOrEmpty(statusFilter) ? TaskStatusExtensions.Active : statusFilter;
            var filterDto = new FilterTaskDto
            {
                StatusFilter = effectiveStatusFilter == "All" ? null : effectiveStatusFilter,
                SortingField = sortingField,
            };
            tasks = await this.taskApiService.GetAllAssignedTasksFilteredAsync(this.currentUserService.GetCurrentUserId(), filterDto);
        }

        model.AssignedTasks = tasks.Adapt<List<TaskItemViewModel>>();
    }

    private async Task<IEnumerable<TaskItemDto>> SearchTasksAsync(int userId, string searchCriterion, string searchValue)
    {
        var searchModel = new SearchDto();

        switch (searchCriterion)
        {
            case "Title":
                searchModel.Title = searchValue;
                break;
            case "CreatedAt":

                if (DateTime.TryParse(searchValue, CultureInfo.InvariantCulture, DateTimeStyles.None, out var created))
                {
                    searchModel.CreatedAt = created;
                }

                break;
            case "DueDate":

                if (DateTime.TryParse(searchValue, CultureInfo.InvariantCulture, DateTimeStyles.None, out var due))
                {
                    searchModel.DueDate = due;
                }

                break;
            default:
                break;
        }

        return await this.taskApiService.SearchAsync(userId, searchModel);
    }
}
