using KeyGeneration.Contracts;

namespace KeyGeneration.Producer.Services;

public interface IKeyPublisher
{
    Task PublishAsync(KeyGeneratedMessage message, CancellationToken ct = default);
}
