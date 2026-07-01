using CoreLayer.RabbitMQ;
using Microsoft.Extensions.Configuration;
using RabbitMQ.Client;
using System.Text;
using System.Text.Json;

namespace DataAccessLayer.RabbitMQ;

public class RabbitMQPublisher : IRabbitMQPublisher, IDisposable
{
    private readonly IConfiguration _configuration;

    private readonly IConnection _connection;
    private readonly string _exchangeName;

    private IChannel? _channel;

    public RabbitMQPublisher(IConfiguration configuration,IConnection connection)
    {
        _configuration = configuration;
        _connection = connection;
        _exchangeName = _configuration["RabbitMQ_Products_Exchange"] ?? "default_exchange"; 

    }

    private async Task EnsureChannelAsync()
    {
        if (_channel != null) return;

        _channel = await _connection.CreateChannelAsync();

        await _channel.ExchangeDeclareAsync(
            exchange: _exchangeName,
            type: ExchangeType.Headers,
            durable: true);
    }

    public async Task Publish<T>(Dictionary<string, object> headers, T message)
    {
        await EnsureChannelAsync();

        string messageJson = JsonSerializer.Serialize(message);
        byte[] messagBodyInBytes = Encoding.UTF8.GetBytes(messageJson);


        //publish message
        var basicPrperties = new BasicProperties();
        basicPrperties.Headers = headers!;

        await _channel!.BasicPublishAsync(exchange: _exchangeName, routingKey: string.Empty, mandatory: false,basicProperties: basicPrperties,body: messagBodyInBytes);
    }


    public void Dispose()
    {
           _channel?.Dispose();
    }

}
