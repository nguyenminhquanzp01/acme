using ACME.Configuration;
using Microsoft.Extensions.Options;

public class HostedValidationService : TimedHostedService
{
    private readonly IOptions<ACMEServerOptions> _options;

    public HostedValidationService(IOptions<ACMEServerOptions> options,
        IServiceProvider services, ILogger<TimedHostedService> logger)
        : base(services, logger)
    {
        _options = options;
    }

    protected override bool EnableService => _options.Value.HostedWorkers?.EnableValidationService == true;
    protected override TimeSpan TimerInterval => TimeSpan.FromSeconds(_options.Value.HostedWorkers!.ValidationCheckInterval);


    protected override async Task DoWork(IServiceProvider services, CancellationToken cancellationToken)
    {
        var validationWorker = services.GetRequiredService<IValidationWorker>();
        await validationWorker.RunAsync(cancellationToken);
    }
}