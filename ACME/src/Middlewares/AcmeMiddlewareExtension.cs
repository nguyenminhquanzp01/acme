namespace ACME.Middlewares;

public static class AcmeMiddlewareExtensions
{
    public static IApplicationBuilder UseAcmeServer(this IApplicationBuilder builder)
    {
        return builder.UseMiddleware<AcmeMiddleware>();
    }
}