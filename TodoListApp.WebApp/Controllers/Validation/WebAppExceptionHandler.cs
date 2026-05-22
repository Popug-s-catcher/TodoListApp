using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using TodoListApp.WebApp.Services.Validation;
using TodoListApp.WebApp.ViewModels;

namespace TodoListApp.WebApp.Controllers.Validation;

public static class WebAppExceptionHandler
{
    private const string ErrorMessage = "ErrorMessage";

    /// <summary>
    /// Handles an exception and returns an appropriate IActionResult for MVC controllers.
    /// Logs the exception and optionally redirects to error page or shows a view with message.
    /// </summary>
    /// <param name="ex">The caught exception.</param>
    /// <param name="logger">The logger instance.</param>
    /// <param name="controller">The controller instance (to access View, RedirectToAction, TempData).</param>
    /// <param name="fallbackView">View name to return for client errors (default "Error").</param>
    /// <param name="customMessage">Optional custom error message for user feedback.</param>
    /// <returns>IActionResult representing error view or redirect.</returns>
    public static IActionResult HandleException(
        Exception ex,
        ILogger logger,
        Controller controller,
        string fallbackView = "Error",
        string? customMessage = null)
    {
        logger.LogError(ex, "An error occurred: {Message}", ex.Message);

        // Prepare ErrorViewModel
        var errorViewModel = new ErrorViewModel
        {
            RequestId = Activity.Current?.Id ?? controller.HttpContext.TraceIdentifier,
        };

        // Handle specific known exceptions
        if (ex is TodoListApiException apiEx)
        {
            if (apiEx.StatusCode == 404)
            {
                controller.TempData[ErrorMessage] = customMessage ?? "The requested resource was not found.";
                return controller.RedirectToAction("Index", "Home");
            }

            if (apiEx.StatusCode == 400)
            {
                controller.TempData[ErrorMessage] = customMessage ?? "Invalid request data.";
                return controller.View(fallbackView, errorViewModel);
            }

            controller.TempData[ErrorMessage] = customMessage ?? "An error occurred while communicating with the server.";
            return controller.View(fallbackView, errorViewModel);
        }

        if (ex is HttpRequestException)
        {
            controller.TempData[ErrorMessage] = customMessage ?? "Unable to reach the server. Please try again later.";
            return controller.View(fallbackView, errorViewModel);
        }

        if (ex is TaskCanceledException or TimeoutException)
        {
            controller.TempData[ErrorMessage] = "The request timed out. Please try again.";
            return controller.View(fallbackView, errorViewModel);
        }

        if (ex is ArgumentException or InvalidOperationException)
        {
            controller.TempData[ErrorMessage] = customMessage ?? "Invalid data format.";
            return controller.View(fallbackView, errorViewModel);
        }

        // Unexpected error - show generic error view with model
        controller.TempData[ErrorMessage] = customMessage ?? "An internal server error occurred.";
        return controller.View(fallbackView, errorViewModel);
    }

    /// <summary>
    /// Handles exceptions that occur during form POST operations.
    /// Logs the error, adds a model error to the ModelState, and returns the same view with the original model.
    /// </summary>
    /// <typeparam name="TModel">The type of the view model.</typeparam>
    /// <param name="ex">The caught exception.</param>
    /// <param name="logger">The logger instance.</param>
    /// <param name="controller">The controller instance.</param>
    /// <param name="viewName">The name of the view to render.</param>
    /// <param name="model">The model to pass back to the view.</param>
    /// <param name="customMessage">Optional user-friendly error message.</param>
    /// <returns>IActionResult with the specified view and model.</returns>
    public static IActionResult HandleFormException<TModel>(
        Exception ex,
        ILogger logger,
        Controller controller,
        string viewName,
        TModel model,
        string? customMessage = null)
    {
        logger.LogError(ex, "Error processing form: {Message}", ex.Message);

        // Determine a user-friendly error message based on exception type
        string userMessage = customMessage ?? "An error occurred. Please try again.";
        if (ex is TodoListApiException apiEx)
        {
            if (apiEx.StatusCode == 404)
            {
                userMessage = "The requested resource was not found.";
            }
            else if (apiEx.StatusCode == 400)
            {
                userMessage = "Invalid data submitted.";
            }
            else
            {
                userMessage = "Server communication error. Please try again.";
            }
        }
        else if (ex is HttpRequestException)
        {
            userMessage = "Unable to reach the server. Please check your connection.";
        }
        else if (ex is TaskCanceledException or TimeoutException)
        {
            userMessage = "The request timed out. Please try again.";
        }

        controller.ModelState.AddModelError(string.Empty, userMessage);
        return controller.View(viewName, model);
    }
}
