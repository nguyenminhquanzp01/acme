using ACME.Services.Abstract;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace ACME.Filters;

public class AddNextNonceAttribute() : ServiceFilterAttribute(typeof(AddNextNonceFilter));

public class AddNextNonceFilter(INonceService nonceService, ILogger<AddNextNonceFilter> logger)
    : IAsyncActionFilter, IAsyncExceptionFilter
{
    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        await next.Invoke();
        await AddNonceHeader(context.HttpContext);
    }

    public async Task OnExceptionAsync(ExceptionContext context)
    {
        await AddNonceHeader(context.HttpContext);
    }

    private async Task AddNonceHeader(HttpContext httpContext)
    {
        if (httpContext.Response.Headers.ContainsKey("Replay-Nonce"))
            return;

        var newNonce = await nonceService.CreateNonceAsync(httpContext.RequestAborted);
        httpContext.Response.Headers.Add("Replay-Nonce", newNonce.Token);

        logger.LogInformation($"Added Replay-Nonce: {newNonce.Token}");
    }

}