using System.Text;
using System.Text.Json;
using FinVault.Notification.Domain.Entities;
using FinVault.Notification.Infrastructure.Persistence;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace FinVault.Notification.Infrastructure.Services;

public class RabbitMqConsumerService(
    IServiceScopeFactory scopeFactory,
    IConfiguration configuration,
    ILogger<RabbitMqConsumerService> logger) : BackgroundService
{
    private const string ExchangeName = "finvault-events";
    private const string QueueName = "notification-service-queue";

    private static readonly string[] RoutingKeys =
    [
        "transaction.completed",
        "loan.status.changed",
        "account.created",
        "card.issued"
    ];

    private IConnection? _connection;
    private IModel? _channel;

    protected override Task ExecuteAsync(CancellationToken stoppingToken)
    {
        try
        {
            var factory = new ConnectionFactory
            {
                HostName = configuration["RabbitMQ:Host"] ?? "localhost",
                Port = int.Parse(configuration["RabbitMQ:Port"] ?? "5672"),
                UserName = configuration["RabbitMQ:Username"] ?? "guest",
                Password = configuration["RabbitMQ:Password"] ?? "guest",
                DispatchConsumersAsync = true
            };

            _connection = factory.CreateConnection();
            _channel = _connection.CreateModel();

            _channel.ExchangeDeclare(ExchangeName, ExchangeType.Topic, durable: true);
            _channel.QueueDeclare(QueueName, durable: true, exclusive: false, autoDelete: false);

            foreach (var key in RoutingKeys)
                _channel.QueueBind(QueueName, ExchangeName, key);

            var consumer = new AsyncEventingBasicConsumer(_channel);
            consumer.Received += async (_, ea) =>
            {
                try
                {
                    var body = Encoding.UTF8.GetString(ea.Body.ToArray());
                    var routingKey = ea.RoutingKey;
                    await ProcessEventAsync(routingKey, body);
                    _channel.BasicAck(ea.DeliveryTag, false);
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, "Error processing message with routing key {RoutingKey}", ea.RoutingKey);
                    _channel.BasicNack(ea.DeliveryTag, false, true);
                }
            };

            _channel.BasicConsume(QueueName, false, consumer);
            logger.LogInformation("RabbitMQ consumer started, listening on queue {Queue}", QueueName);
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Failed to connect to RabbitMQ. Consumer will not process events.");
        }

        return Task.CompletedTask;
    }

    private async Task ProcessEventAsync(string routingKey, string body)
    {
        using var scope = scopeFactory.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<NotificationDbContext>();

        var json = JsonDocument.Parse(body);
        var root = json.RootElement;

        var userId = root.TryGetProperty("UserId", out var uid)
            ? uid.GetGuid()
            : root.TryGetProperty("userId", out var uid2)
                ? uid2.GetGuid()
                : Guid.Empty;

        if (userId == Guid.Empty)
        {
            logger.LogWarning("Event {RoutingKey} missing UserId, skipping", routingKey);
            return;
        }

        var (title, message, type) = routingKey switch
        {
            "transaction.completed" => (
                "Transaction Completed",
                "Your transaction has been completed successfully.",
                "TransactionCompleted"),
            "loan.status.changed" => (
                "Loan Status Changed",
                "Your loan application status has been updated.",
                "LoanStatusChanged"),
            "account.created" => (
                "Account Created",
                "Your new account has been created successfully.",
                "AccountCreated"),
            "card.issued" => (
                "Card Issued",
                "Your new card has been issued successfully.",
                "CardIssued"),
            _ => ($"Event: {routingKey}", $"An event occurred: {routingKey}", routingKey)
        };

        var notification = new Domain.Entities.Notification
        {
            UserId = userId,
            Title = title,
            Message = message,
            Type = type
        };

        var emailLog = new EmailLog
        {
            UserId = userId,
            ToEmail = $"{userId}@finvault.com",
            Subject = title,
            Body = message
        };

        db.Notifications.Add(notification);
        db.EmailLogs.Add(emailLog);
        await db.SaveChangesAsync();

        logger.LogInformation("Processed {RoutingKey} event for user {UserId}", routingKey, userId);
    }

    public override void Dispose()
    {
        _channel?.Close();
        _connection?.Close();
        base.Dispose();
    }
}
