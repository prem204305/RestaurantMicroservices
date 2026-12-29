using Microsoft.Extensions.Options;
using OrderService.Configuration;
using RabbitMQ.Client;

namespace OrderService.Messaging;

public class RabbitMqConnection
{
    private readonly RabbitMqSettings _settings;

    public RabbitMqConnection(
        IOptions<RabbitMqSettings> options)
    {
        _settings = options.Value;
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
}