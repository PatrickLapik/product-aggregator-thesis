using System.ClientModel;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Options;
using OllamaSharp;
using OpenAI;
using ProductAggregator.Infrastructure.Options;

namespace ProductAggregator.Infrastructure.AI;

public interface IAIClientFactory
{
    IChatClient CreateChatClient();
    IEmbeddingGenerator<string, Embedding<float>> CreateEmbeddingGenerator();
}

public class AIClientFactory(IOptions<AIClientOptions> options) : IAIClientFactory
{
    private readonly AIClientOptions _options = options.Value;

    public IChatClient CreateChatClient()
    {
        return _options.Chat.Provider switch
        {
            AIProviderType.Ollama => CreateOllamaChatClient(_options.Chat),
            AIProviderType.OpenAI => CreateOpenAIChatClient(_options.Chat),
            _ => throw new ArgumentOutOfRangeException(
                nameof(_options.Chat.Provider),
                "Unknown AI provider type"
            ),
        };
    }

    public IEmbeddingGenerator<string, Embedding<float>> CreateEmbeddingGenerator()
    {
        return _options.Embedding.Provider switch
        {
            AIProviderType.Ollama => CreateOllamaEmbeddingGenerator(_options.Embedding),
            AIProviderType.OpenAI => CreateOpenAIEmbeddingGenerator(_options.Embedding),
            _ => throw new ArgumentOutOfRangeException(
                nameof(_options.Embedding.Provider),
                "Unknown AI provider type"
            ),
        };
    }

    private static OllamaApiClient CreateOllamaChatClient(ChatClientOptions options)
    {
        if (string.IsNullOrEmpty(options.BaseUrl))
            throw new InvalidOperationException("BaseUrl is required for Ollama provider");

        return new OllamaApiClient(new Uri(options.BaseUrl), options.Model);
    }

    private static IChatClient CreateOpenAIChatClient(ChatClientOptions options)
    {
        if (string.IsNullOrEmpty(options.ApiKey))
            throw new InvalidOperationException("ApiKey is required for OpenAI provider");

        var clientOptions = new OpenAIClientOptions();
        if (!string.IsNullOrEmpty(options.BaseUrl))
        {
            clientOptions.Endpoint = new Uri(options.BaseUrl);
        }

        var apiKey = new ApiKeyCredential(options.ApiKey);

        var client = new OpenAIClient(apiKey, clientOptions)
            .GetChatClient(options.Model)
            .AsIChatClient();
        return client;
    }

    private static OllamaApiClient CreateOllamaEmbeddingGenerator(EmbeddingClientOptions options)
    {
        if (string.IsNullOrEmpty(options.BaseUrl))
            throw new InvalidOperationException("BaseUrl is required for Ollama provider");

        return new OllamaApiClient(new Uri(options.BaseUrl), options.Model);
    }

    private static IEmbeddingGenerator<string, Embedding<float>> CreateOpenAIEmbeddingGenerator(
        EmbeddingClientOptions options
    )
    {
        if (string.IsNullOrEmpty(options.ApiKey))
            throw new InvalidOperationException("ApiKey is required for OpenAI provider");

        var clientOptions = new OpenAIClientOptions();
        if (!string.IsNullOrEmpty(options.BaseUrl))
        {
            clientOptions.Endpoint = new Uri(options.BaseUrl);
        }

        var apiKey = new ApiKeyCredential(options.ApiKey);

        var client = new OpenAIClient(apiKey, clientOptions)
            .GetEmbeddingClient(options.Model)
            .AsIEmbeddingGenerator();

        return client;
    }
}
