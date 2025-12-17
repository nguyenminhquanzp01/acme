using ACME.Services.Abstract;
using Microsoft.AspNetCore.Http.Extensions;
using Microsoft.AspNetCore.Mvc.Filters;

namespace ACME.Filters;

public class ValidateAcmeRequestFilter(
    IAcmeRequestProvider requestProvider,
    IRequestValidationService validationService)
    : IAsyncActionFilter
{
    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        if (HttpMethods.IsPost(context.HttpContext.Request.Method))
        {
            var acmeRequest = requestProvider.GetRequest();
            var acmeHeader = requestProvider.GetHeader();
            await validationService.ValidateRequestAsync(acmeRequest, acmeHeader,
                context.HttpContext.Request.GetDisplayUrl(), context.HttpContext.RequestAborted);
        }

        await next();
    }
}