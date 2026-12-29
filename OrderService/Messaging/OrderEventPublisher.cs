using System.Text;
using System.Text.Json;
using OrderService.Contracts;
using RabbitMQ.Client;

namespace OrderService.Messaging;

public class OrderEventPublisher
{
    private readonly RabbitMqConnection _rabbitMqConnection;

    public OrderEventPublisher(RabbitMqConnection rabbitMqConnection)
    {
        _rabbitMqConnection = rabbitMqConnection;
    }

    public async Task PublishOrderCreatedAsync(OrderCreatedEvent orderEvent)
    {
        var connection = await _rabbitMqConnection.ConnectAsync();

        await using var channel = await connection.CreateChannelAsync();

        await channel.ExchangeDeclareAsync(
            exchange: "restaurant.order",
            type: ExchangeType.Direct,
            durable: true);

        await channel.QueueDeclareAsync(
      queue: "payment.order-created",
      durable: true,
      exclusive: false,
      autoDelete: false,
      arguments: new Dictionary<string, object?>
      {
        { "x-dead-letter-exchange", "" },
        { "x-dead-letter-routing-key", "payment.order-created.dlq" }
      });

        await channel.QueueBindAsync(
            queue: "payment.order-created",
            exchange: "restaurant.order",
            routingKey: "order.created");

        var message = JsonSerializer.Serialize(orderEvent);
        var body = Encoding.UTF8.GetBytes(message);

        var properties = new BasicProperties
        {
            Persistent = true
        };

        await channel.BasicPublishAsync(
            exchange: "restaurant.order",
            routingKey: "order.created",
            mandatory: true,
            basicProperties: properties,
            body: body);
    }
}