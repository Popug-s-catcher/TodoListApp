using Microsoft.AspNetCore.Mvc;
using TodoListApp.WebApp.Services.Interfaces;
using TodoListApp.WebApp.ViewModels;

namespace TodoListApp.WebApp.Controllers;

public abstract class BaseController(ICurrentUserService currentUserService)
    : Controller
{
    protected readonly ICurrentUserService currentUserService = currentUserService;

    /// <summary>
    /// Sets the CurrentUserId on any BaseViewModel and returns the ViewResult.
    /// </summary>
    protected IActionResult ViewWithUser<TModel>(TModel model)
        where TModel : BaseViewModel
    {
        model.CurrentUserId = this.currentUserService.GetCurrentUserId();
        return this.View(model);
    }

    protected IActionResult ViewWithUser<TModel>(string viewName, TModel model)
        where TModel : BaseViewModel
    {
        model.CurrentUserId = this.currentUserService.GetCurrentUserId();
        return this.View(viewName, model);
    }

    /// <summary>
    /// Overload for views that don't use a model (or use a non‑BaseViewModel).
    /// In that case you can set ViewBag.CurrentUserId as a fallback.
    /// </summary>
    protected IActionResult ViewWithUser()
    {
        this.ViewBag.CurrentUserId = this.currentUserService.GetCurrentUserId();
        return this.View();
    }
}
