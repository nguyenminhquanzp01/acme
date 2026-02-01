using ACME.Configuration;
using Microsoft.Extensions.Options;

public class HostedIssuanceService : TimedHostedService
{
    private readonly IOptions<ACMEServerOptions> _options;

    public HostedIssuanceService(IOptions<ACMEServerOptions> options,
        IServiceProvider services, ILogger<TimedHostedService> logger)
        : base(services, logger)
    {
        _options = options;
    }

    protected override bool EnableService => _options.Value.HostedWorkers?.EnableIssuanceService == true;
    protected override TimeSpan TimerInterval => TimeSpan.FromSeconds(_options.Value.HostedWorkers!.ValidationCheckInterval);

    protected override async Task DoWork(IServiceProvider services, CancellationToken cancellationToken)
    {
        var issuanceWorker = services.GetRequiredService<IIssuanceWorker>();
        await issuanceWorker.RunAsync(cancellationToken);
    }
}