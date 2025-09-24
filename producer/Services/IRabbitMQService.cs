namespace producer.Services;

public interface IRabbitMQService
{
    void Publish<T>(T message);
}