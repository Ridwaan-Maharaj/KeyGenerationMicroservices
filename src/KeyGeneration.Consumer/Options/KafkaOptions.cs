namespace KeyGeneration.Consumer.Options;

public class KafkaOptions
{
    public const string SectionName = "Kafka";
    public string BootstrapServers { get; set; } = "localhost:9092";
    public string Topic { get; set; } = "key-generation";
    public string GroupId { get; set; } = "key-consumer-group";
}
