namespace FinVault.Transaction.Application.Interfaces;

public interface IEventPublisher
{
    Task PublishAsync(string routingKey, object message, CancellationToken cancellationToken = default);
}
