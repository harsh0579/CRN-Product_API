using Microsoft.AspNetCore.Mvc.Filters;

namespace CRN.ProductApi.API.Filters;

/// <summary>
/// A small example of a cross-cutting concern implemented as an action filter,
/// rather than repeating logging code inside every controller action.
/// </summary>
public class ActionLoggingFilter : IActionFilter
{
    private readonly ILogger<ActionLoggingFilter> _logger;

    public ActionLoggingFilter(ILogger<ActionLoggingFilter> logger)
    {
        _logger = logger;
    }

    public void OnActionExecuting(ActionExecutingContext context)
    {
        _logger.LogInformation("Executing {Action} with arguments {@Arguments}",
            context.ActionDescriptor.DisplayName, context.ActionArguments);
    }

    public void OnActionExecuted(ActionExecutedContext context)
    {
        _logger.LogInformation("Executed {Action} -> {StatusCode}",
            context.ActionDescriptor.DisplayName,
            (context.Result as Microsoft.AspNetCore.Mvc.ObjectResult)?.StatusCode ?? 200);
    }
}
