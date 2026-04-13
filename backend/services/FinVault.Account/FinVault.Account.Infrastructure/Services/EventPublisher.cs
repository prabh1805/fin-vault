using System.Text;
using System.Text.Json;
using FinVault.Account.Application.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using RabbitMQ.Client;

namespace FinVault.Account.Infrastructure.Services;

public class EventPublisher(IConfiguration configuration, ILogger<EventPublisher> logger) : IEventPublisher
{
    private const string ExchangeName = "finvault-events";

    public Task PublishAsync(string routingKey, object message, CancellationToken cancellationToken = default)
    {
        try
        {
            var factory = new ConnectionFactory
            {
                HostName = configuration["RabbitMQ:Host"] ?? "localhost",
                Port = int.Parse(configuration["RabbitMQ:Port"] ?? "5672"),
                UserName = configuration["RabbitMQ:Username"] ?? "guest",
                Password = configuration["RabbitMQ:Password"] ?? "guest"
            };

            using var connection = factory.CreateConnection();
            using var channel = connection.CreateModel();

            channel.ExchangeDeclare(ExchangeName, ExchangeType.Topic, durable: true);

            var json = JsonSerializer.Serialize(message);
            var body = Encoding.UTF8.GetBytes(json);

            channel.BasicPublish(ExchangeName, routingKey, null, body);
            logger.LogInformation("Published event {RoutingKey} to {Exchange}", routingKey, ExchangeName);
        }
        catch (Exception ex)
        {
            // Non-critical: log and continue — don't fail the request if RabbitMQ is down
            logger.LogWarning(ex, "Failed to publish event {RoutingKey}", routingKey);
        }

        return Task.CompletedTask;
    }
}
