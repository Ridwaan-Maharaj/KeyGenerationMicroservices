using System.Text.Json;
using Confluent.Kafka;
using KeyGeneration.Consumer.Options;
using KeyGeneration.Contracts;
using Microsoft.Extensions.Options;

namespace KeyGeneration.Consumer.Workers;

public class KeyConsumerWorker : BackgroundService
{
    private readonly IConsumer<string, string> _consumer;
    private readonly KafkaOptions _options;
    private readonly ILogger<KeyConsumerWorker> _logger;

    public KeyConsumerWorker(IOptions<KafkaOptions> options, ILogger<KeyConsumerWorker> logger)
    {
        _options = options.Value;
        _logger = logger;

        var config = new ConsumerConfig
        {
            BootstrapServers = _options.BootstrapServers,
            GroupId = _options.GroupId,
            AutoOffsetReset = AutoOffsetReset.Earliest,
            EnableAutoCommit = true
        };
        _consumer = new ConsumerBuilder<string, string>(config).Build();
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _consumer.Subscribe(_options.Topic);
        _logger.LogInformation("Subscribed to topic {Topic}", _options.Topic);

        try
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                var result = await Task.Run(() => _consumer.Consume(stoppingToken), stoppingToken);
                if (result?.Message is null) continue;

                var payload = JsonSerializer.Deserialize<KeyGeneratedMessage>(result.Message.Value);
                _logger.LogInformation(
                    "Consumed key {Key} from partition {Partition} at offset {Offset}",
                    payload?.Key, result.Partition.Value, result.Offset.Value);
            }
        }
        catch (OperationCanceledException)
        {
            _logger.LogInformation("Consumer shutting down");
        }
        finally
        {
            _consumer.Close();
        }
    }

    public override void Dispose()
    {
        _consumer.Dispose();
        base.Dispose();
    }
}
