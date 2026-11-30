using Microsoft.AspNetCore.Mvc.Filters;

namespace Salary360.API.Filters;

public sealed class DashboardNoStoreFilter : IAsyncActionFilter
{
    public Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        context.HttpContext.Response.Headers.CacheControl = "private, no-store";
        return next();
    }
}