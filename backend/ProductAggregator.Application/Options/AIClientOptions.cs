namespace ProductAggregator.Application.Options;

public class AIClientOptions
{
    public ChatClientOptions Chat { get; set; } = new();
    public EmbeddingClientOptions Embedding { get; set; } = new();
}

public class ChatClientOptions
{
    public AIProviderType Provider { get; set; } = AIProviderType.Ollama;
    public string Model { get; set; } = string.Empty;
    public string? BaseUrl { get; set; }
    public string? ApiKey { get; set; }
}

public class EmbeddingClientOptions
{
    public AIProviderType Provider { get; set; } = AIProviderType.Ollama;
    public string Model { get; set; } = string.Empty;
    public string? BaseUrl { get; set; }
    public string? ApiKey { get; set; }
}

public enum AIProviderType
{
    Ollama,
    OpenAI,
    AzureOpenAI,
    Gemini,
}
