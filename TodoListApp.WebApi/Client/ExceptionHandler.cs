using Microsoft.AspNetCore.Mvc;

namespace TodoListApp.WebApi.Client;

public static class ExceptionHandler
{
    /// <summary>
    /// Logs the exception and returns a standardized error response.
    /// </summary>
    /// <param name="ex">The caught exception.</param>
    /// <param name="logger">The logger instance.</param>
    /// <param name="customMessage">Optional custom error message for the response.</param>
    /// <returns>An IActionResult with appropriate status code.</returns>
    public static IActionResult HandleException(Exception ex, ILogger logger, string? customMessage = null)
    {
        logger.LogError(ex, "An error occurred: {Message}", ex.Message);

        if (ex is InvalidCastException or InvalidOperationException)
        {
            return new BadRequestObjectResult(customMessage ?? "Invalid data format or mapping failure.");
        }

        if (ex is ArgumentNullException or ArgumentException)
        {
            return new BadRequestObjectResult(customMessage ?? "Invalid input data.");
        }

        if (ex is Microsoft.EntityFrameworkCore.DbUpdateConcurrencyException)
        {
            return new ConflictObjectResult("The data was modified or deleted by another user.");
        }

        if (ex is Microsoft.EntityFrameworkCore.DbUpdateException)
        {
            return new ConflictObjectResult("Database constraint violation. Check related data.");
        }

        // Fallback for unexpected errors (HTTP 500)
        return new ObjectResult(customMessage ?? "An internal server error occurred.")
        {
            StatusCode = StatusCodes.Status500InternalServerError,
        };
    }
}
