using System.Text.Json;
using Confluent.Kafka;
using KeyGeneration.Contracts;
using KeyGeneration.Producer.Options;
using Microsoft.Extensions.Options;

namespace KeyGeneration.Producer.Services;

public class KafkaKeyPublisher : IKeyPublisher, IDisposable
{
    private readonly IProducer<string, string> _producer;
    private readonly KafkaOptions _options;

    public KafkaKeyPublisher(IOptions<KafkaOptions> options)
    {
        _options = options.Value;
        var config = new ProducerConfig { BootstrapServers = _options.BootstrapServers };
        _producer = new ProducerBuilder<string, string>(config).Build();
    }

    public async Task PublishAsync(KeyGeneratedMessage message, CancellationToken ct = default)
    {
        var kafkaMessage = new Message<string, string> 
        {
            Key = message.Key,
            Value = JsonSerializer.Serialize(message)
        };
        await _producer.ProduceAsync(_options.Topic, kafkaMessage, ct);
    }

    public void Dispose() => _producer.Dispose();
}
