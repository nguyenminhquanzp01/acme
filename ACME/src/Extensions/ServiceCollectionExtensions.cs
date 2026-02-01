using ACME.Configuration;
using ACME.Filters;
using ACME.Middlewares;
using ACME.ModelBinding;
using ACME.Services;
using ACME.Services.Abstract;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json.Serialization;

namespace ACME.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddAcmeServer(this IServiceCollection services, IConfiguration configuration,
        string sectionName = "AcmeServer")
    {
        services.AddControllers()
            .AddJsonOptions(options =>
            {
                // Bỏ qua các trường có value null khi response JSON
                options.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
            });

        services.AddTransient<AcmeRequestReader>();//read request body (Jws) and bind to IAcmeRequestProvider

        services.AddScoped<IAcmeRequestProvider, DefaultRequestProvider>();

        services.AddScoped<IRequestValidationService, DefaultRequestValidationService>();
        services.AddScoped<INonceService, DefaultNonceService>();
        services.AddScoped<IAccountService, DefaultAccountService>();
        services.AddScoped<IOrderService, DefaultOrderService>();

        services.AddScoped<IAuthorizationFactory, DefaultAuthorizationFactory>();
        //
        services.AddScoped<IIssuanceWorker, IssuanceWorker>();
        services.AddScoped<IValidationWorker, ValidationWorker>();

        services.AddHttpClient<Http01ChallengeValidator>();
        services.AddScoped<Dns01ChallengeValidator>();
        services.AddScoped<IChallengeValidatorFactory, DefaultChallengeValidatorFactory>();

        services.AddScoped<AddNextNonceFilter>();
        services.AddScoped<ICertificateIssuer, DefaultCertificateIssuer>();
        services.AddScoped<ICsrValidator, DefaultCsrValidator>();
        services.AddHostedService<HostedValidationService>();
        services.AddHostedService<HostedIssuanceService>();

        services.Configure<MvcOptions>(opt =>
        {
            opt.Filters.Add(typeof(AcmeExceptionFilter));
            opt.Filters.Add(typeof(ValidateAcmeRequestFilter));//validates JWS, nonce, signature, url, alg, kid/jwk
            opt.Filters.Add(typeof(AcmeIndexLinkFilter));

            opt.ModelBinderProviders.Insert(0, new AcmeModelBindingProvider());
        });

        var acmeServerConfig = configuration.GetSection(sectionName);
        var acmeServerOptions = new ACMEServerOptions();
        acmeServerConfig.Bind(acmeServerOptions);

        services.Configure<ACMEServerOptions>(acmeServerConfig);

        return services;
    }
}