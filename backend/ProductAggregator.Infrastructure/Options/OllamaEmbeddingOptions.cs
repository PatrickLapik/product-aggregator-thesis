namespace ProductAggregator.Infrastructure.Options;

public class OllamaEmbeddingOptions
{
    public string BaseUrl { get; set; } = "http://localhost:11434/api/embed";
    public string Model { get; set; } = "embeddinggemma";
}