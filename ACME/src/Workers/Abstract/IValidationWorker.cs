public interface IValidationWorker
{
    Task RunAsync(CancellationToken cancellationToken);
}