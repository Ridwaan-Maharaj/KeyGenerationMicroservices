namespace KeyGeneration.Contracts;

public record KeyGeneratedMessage
{
    public required string Key { get; init; }
    public required DateTime GeneratedAtUtc { get; init; }
    public string? RequestedBy { get; init; }
}
