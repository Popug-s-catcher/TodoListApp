using Mapster;
using Microsoft.AspNetCore.Mvc;
using TodoListApp.WebApi.Dto;
using TodoListApp.WebApp.Services.Interfaces;
using TodoListApp.WebApp.ViewModels;

namespace TodoListApp.WebApp.Controllers;

[Route("Tag")]
public class TagController(ITagApiService tagApiService, ITaskItemApiService taskApiService, ICurrentUserService currentUserService)
    : BaseController(currentUserService)
{
    private const string FormView = "TagForm";
    private const string DetailsView = "TagDetails";

    [HttpGet("")]
    [HttpGet("Index")]
    public IActionResult Index() => this.RedirectToAction("Index", "Home", new { view = "Tags" });

    [HttpGet("Details/{id:int}")]
    public async Task<IActionResult> Details(int id)
    {
        if (!this.ModelState.IsValid)
        {
            return this.View();
        }

        try
        {
            var tag = await tagApiService.GetByIdAsync(id);
            if (tag == null)
            {
                return this.NotFound();
            }

            var userId = this.currentUserService.GetCurrentUserId();
            var tasks = await taskApiService.GetTasksByTagAsync(userId, id);
            var taskViewModels = tasks.Adapt<List<TaskItemViewModel>>();

            var model = new TagDetailsViewModel
            {
                Tag = tag.Adapt<TagViewModel>(),
                Tasks = taskViewModels,
            };
            return this.ViewWithUser(DetailsView, model);
        }
        catch
        {
            this.TempData["ErrorMessage"] = "Unable to load tag details.";
            return this.RedirectToAction("Index", "Home", new { view = "Tags" });
        }
    }

    [HttpGet("Create")]
    public IActionResult Create() => this.ViewWithUser(FormView, new TagViewModel());

    [HttpPost("Create")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(TagViewModel model)
    {
        if (!this.ModelState.IsValid)
        {
            return this.View(FormView, model);
        }

        try
        {
            await tagApiService.AddAsync(model.Adapt<TagDto>());
            this.TempData["SuccessMessage"] = "Tag created successfully.";
            return this.RedirectToAction(nameof(this.Index));
        }
        catch
        {
            this.ModelState.AddModelError(string.Empty, "Failed to create tag.");
            return this.View(FormView, model);
        }
    }

    [HttpGet("Edit/{id:int}")]
    public async Task<IActionResult> Edit(int id)
    {
        if (!this.ModelState.IsValid)
        {
            return this.View();
        }

        var tag = await tagApiService.GetByIdAsync(id);
        if (tag == null)
        {
            return this.NotFound();
        }

        return this.ViewWithUser(FormView, tag.Adapt<TagViewModel>());
    }

    [HttpPost("Edit/{id:int}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, TagViewModel model)
    {
        if (!this.ModelState.IsValid)
        {
            return this.View(FormView, model);
        }

        try
        {
            var dto = model.Adapt<TagDto>();
            await tagApiService.UpdateAsync(id, dto);
            this.TempData["SuccessMessage"] = "Tag updated successfully.";
            return this.RedirectToAction(nameof(this.Index));
        }
        catch
        {
            this.ModelState.AddModelError(string.Empty, "Failed to update tag.");
            return this.View(FormView, model);
        }
    }

    [HttpPost("Delete/{id:int}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        if (!this.ModelState.IsValid)
        {
            return this.View();
        }

        try
        {
            await tagApiService.DeleteAsync(id);
            this.TempData["SuccessMessage"] = "Tag deleted successfully.";
        }
        catch
        {
            this.TempData["ErrorMessage"] = "Failed to delete tag.";
        }

        return this.RedirectToAction(nameof(this.Index));
    }
}
