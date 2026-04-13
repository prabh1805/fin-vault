namespace FinVault.Loan.Application.Interfaces;

public interface IEventPublisher
{
    Task PublishAsync(string routingKey, object message, CancellationToken cancellationToken = default);
}
