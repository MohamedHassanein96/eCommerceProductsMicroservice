namespace CoreLayer.RabbitMQ;

public interface IRabbitMQPublisher
{
    //Task  Publish<T>(T message, PublishOptions options); 
   Task  Publish<T>(Dictionary<string, object> headers, T message);

}
//public class PublishOptions
//{
//    public string RoutingKey { get; set; } = string.Empty;
//    public Dictionary<string, object>? Headers { get; set; }
//}
