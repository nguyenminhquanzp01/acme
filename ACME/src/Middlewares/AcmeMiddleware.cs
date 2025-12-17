using System.Text.Json;
using ACME.HttpModel.Requests;
using ACME.Services.Abstract;

namespace ACME.Middlewares;

public class AcmeMiddleware(RequestDelegate next, AcmeRequestReader requestReader)
{
    public async Task InvokeAsync(HttpContext context, IAcmeRequestProvider requestProvider)
    {
        if (context is null)
            throw new ArgumentNullException(nameof(context));

        if (requestProvider is null)
            throw new ArgumentNullException(nameof(requestProvider));

        if(HttpMethods.IsPost(context.Request.Method))
        {
            var result = await requestReader.ReadAcmeRequest(context.Request);
            requestProvider.Initialize(result);
        }

        await next(context);
    }
}

public class AcmeRequestReader
{
    public async Task<AcmeRawPostRequest> ReadAcmeRequest(HttpRequest request)
    {
        var result = await JsonSerializer.DeserializeAsync<AcmeRawPostRequest>(request.Body);
        return result;
    }
}