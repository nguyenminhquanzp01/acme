public interface IIssuanceWorker
{
    Task RunAsync(CancellationToken cancellationToken);
}