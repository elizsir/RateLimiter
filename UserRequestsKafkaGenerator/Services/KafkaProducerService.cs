using System.Text.Json;
using Confluent.Kafka;
using UserRequestsKafkaGenerator.Exceptions;
using UserRequestsKafkaGenerator.Models;

namespace UserRequestsKafkaGenerator.Services;

public class KafkaProducerService : IDisposable
{
    private readonly IProducer<string, string> _producer;
    private readonly string _topic;

    public KafkaProducerService(string bootstrapServers, string topic)
    {
        if (string.IsNullOrEmpty(bootstrapServers))
        {
            throw new IncorrectBootstrapException();
        }

        if (string.IsNullOrEmpty(topic))
        {
            throw new IncorrectTopicException();
        }
        
        var config = new ProducerConfig
        {
            BootstrapServers = bootstrapServers,
            Acks = Acks.All,
            LingerMs = 5
        };

        _producer = new ProducerBuilder<string, string>(config).Build();
        _topic = topic;
    }

    public async Task SendAsync(KafkaEvent evt, CancellationToken cancellationToken = default)
    {
        string json = JsonSerializer.Serialize(evt);

        var message = new Message<string, string>
        {
            Key = evt.UserId.ToString(),
            Value = json
        };

        try
        {
            await _producer.ProduceAsync(_topic, message, cancellationToken);
        }
        catch (ProduceException<string, string> ex)
        {
            throw new KafkaProducerException();
        }
    }

    public void Dispose()
    {
        _producer.Flush(TimeSpan.FromSeconds(5));
        _producer.Dispose();
    }
}