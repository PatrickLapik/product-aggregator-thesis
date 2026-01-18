namespace ProductAggregator.Infrastructure.Options;

public class OllamaOptions
{
    public string BaseUrl { get; set; } = "http://localhost:11434/api/";
    public EmbeddingOptions Embedding { get; set; } = null!;
    public Chat Chat { get; set; } = null!;
}

public sealed class EmbeddingOptions
{
    public string Model { get; set; } = "embeddinggemma";
}

public sealed class Chat
{
    public string Model { get; set; } = "gemma3";
}
