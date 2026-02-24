using LibraryDiscovery.Domain.Plans;

namespace LibraryDiscovery.Application.Execution;

public interface IStepExecutor
{
    bool CanExecute(DiscoveryAction action);
    Task ExecuteAsync(DiscoveryAction action, DiscoveryExecutionContext ctx, CancellationToken ct);
}