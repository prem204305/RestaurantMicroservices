using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using PaymentService.Configuration;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

using Microsoft.Extensions.DependencyInjection;
using PaymentService.Data;
using PaymentService.Models;
using PaymentService.Contracts;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;

namespace PaymentService.Messaging;

public class OrderCreatedConsumer : BackgroundService
{
    private readonly RabbitMqSettings _settings;
    private readonly IServiceScopeFactory _scopeFactory;

    public OrderCreatedConsumer(
        IOptions<RabbitMqSettings> options, IServiceScopeFactory scopeFactory)
    {
        _settings = options.Value;
        _scopeFactory = scopeFactory;
    }

    public async Task<IConnection> ConnectAsync()
    {
        var factory = new ConnectionFactory
        {
            HostName = _settings.HostName,
            Port = _settings.Port,
            UserName = _settings.UserName,
            Password = _settings.Password
        };

        return await factory.CreateConnectionAsync();
    }

    private async Task PublishToQueueAsync(byte[] body, string queueName, int retryCount, CancellationToken cancellationToken)
    {
        await using var connection = await ConnectAsync();

        var options = new CreateChannelOptions(
            publisherConfirmationsEnabled: true,
            publisherConfirmationTrackingEnabled: true);

        await using var channel = await connection.CreateChannelAsync(options);

        var properties = new BasicProperties
        {
            Persistent = true,
            Headers = new Dictionary<string, object?>
        {
            { "x-retry-count", retryCount }
        }
        };

        await channel.BasicPublishAsync(
            exchange: "",
            routingKey: queueName,
            mandatory: true,
            basicProperties: properties,
            body: body,
            cancellationToken: cancellationToken);
    }
    protected override async Task ExecuteAsync(
    CancellationToken stoppingToken)
    {
        using var connection = await ConnectAsync();

        await using var channel = await connection.CreateChannelAsync();

        Console.WriteLine("PaymentService: RabbitMQ consumer started.");

        await channel.QueueDeclareAsync(
          queue: "payment.order-created",
          durable: true,
          exclusive: false,
          autoDelete: false,
          arguments: new Dictionary<string, object?>
          {
        { "x-dead-letter-exchange", "" },
        { "x-dead-letter-routing-key", "payment.order-created.dlq" }
          },
          cancellationToken: stoppingToken);


        await channel.QueueDeclareAsync(
    queue: "payment.order-created.retry",
    durable: true,
    exclusive: false,
    autoDelete: false,
    arguments: new Dictionary<string, object?>
    {
        { "x-message-ttl", 10000 },
        { "x-dead-letter-exchange", "" },
        { "x-dead-letter-routing-key", "payment.order-created" }
    },
    cancellationToken: stoppingToken);

        await channel.QueueDeclareAsync(
    queue: "payment.order-created.dlq",
    durable: true,
    exclusive: false,
    autoDelete: false,
    cancellationToken: stoppingToken);



        var consumer = new AsyncEventingBasicConsumer(channel);

        consumer.ReceivedAsync += async (sender, eventArgs) =>
        {
            var body = eventArgs.Body.ToArray();

            var retryCount = 0;

            if (eventArgs.BasicProperties.Headers != null &&
                eventArgs.BasicProperties.Headers.TryGetValue("x-retry-count", out var retryHeader))
            {
                retryCount = Convert.ToInt32(retryHeader);
            }
            const int maxRetryCount = 3;

            var message = System.Text.Encoding.UTF8.GetString(body);

            Console.WriteLine($"Received OrderCreated event: {message}");
            try
            {

                var orderEvent = JsonSerializer.Deserialize<OrderCreatedEvent>(message);

                if (orderEvent == null)
                {
                    throw new InvalidOperationException(
                        "Unable to deserialize OrderCreated event.");
                }

                using var scope = _scopeFactory.CreateScope();

                var dbContext = scope.ServiceProvider
                    .GetRequiredService<PaymentDbContext>();


                var existingPayment = await dbContext.Payments
        .AnyAsync(p => p.EventId == orderEvent.EventId);

                if (existingPayment)
                {
                    Console.WriteLine(
                        $"Duplicate event ignored. EventId: {orderEvent.EventId}");

                    await channel.BasicAckAsync(
                        eventArgs.DeliveryTag,
                        multiple: false);

                    return;
                }


                var payment = new Payment
                {
                    EventId = orderEvent.EventId,
                    OrderId = orderEvent.OrderId,
                    Amount = orderEvent.TotalAmount,
                    PaymentMethod = "NotSpecified",
                    Status = "Pending",
                    CreatedAt = DateTime.UtcNow
                };

                dbContext.Payments.Add(payment);

                await dbContext.SaveChangesAsync();

                Console.WriteLine(
                    $"Payment created successfully for OrderId: {payment.OrderId}");

                // Acknowledge only after successful database save.
                await channel.BasicAckAsync(
                    eventArgs.DeliveryTag,
                    multiple: false);
            }
            catch (Exception ex)
            {
                Console.WriteLine(
                    $"Error processing OrderCreated event: {ex.Message}");

                if (retryCount < maxRetryCount)
                {
                    var nextRetryCount = retryCount + 1;

                    await PublishToQueueAsync(
                        body,
                        "payment.order-created.retry",
                        nextRetryCount,
                        stoppingToken);

                    Console.WriteLine(
                        $"Message sent to retry queue. Retry: {nextRetryCount}");

                    await channel.BasicAckAsync(
                        eventArgs.DeliveryTag,
                        multiple: false);
                }
                else
                {
                    await PublishToQueueAsync(
                        body,
                        "payment.order-created.dlq",
                        retryCount,
                        stoppingToken);

                    Console.WriteLine(
                        "Maximum retries reached. Message sent to DLQ.");

                    await channel.BasicAckAsync(
                        eventArgs.DeliveryTag,
                        multiple: false);
                }
            }

        };

        await channel.BasicConsumeAsync(
            queue: "payment.order-created",
            autoAck: false,
            consumer: consumer,
            cancellationToken: stoppingToken);

        await Task.Delay(
            Timeout.Infinite,
            stoppingToken);
    }
}