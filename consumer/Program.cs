using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using shared.Configurations;
using System.Text;

// See https://aka.ms/new-console-template for more information

var configuration = new ConfigurationBuilder()
             .SetBasePath(AppContext.BaseDirectory)
             .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
             .Build();
             
Console.WriteLine("Hello, World!");

var rabbitMQConfiguration = configuration
    .GetSection(nameof(RabbitMQConfiguration))
    .Get<RabbitMQConfiguration>();

var factory = new ConnectionFactory {
    HostName = rabbitMQConfiguration.Server,
    UserName = rabbitMQConfiguration.Username,
    Password = rabbitMQConfiguration.Password
};

using var connection = factory.CreateConnection();
using var channel = connection.CreateModel();

channel.QueueDeclare(
    queue: rabbitMQConfiguration.QueueName,
    durable: false,
    exclusive: false,
    autoDelete: false,
    arguments: null
);

var consumer = new EventingBasicConsumer(channel);

consumer.Received += (sender, args) => 
{
    var body = args.Body.ToArray();
    var message = Encoding.UTF8.GetString(body);
    Console.WriteLine($"Message Recieved: {message}");
};

channel.BasicConsume(queue: rabbitMQConfiguration.QueueName, autoAck: true, consumer: consumer);

Console.ReadLine();