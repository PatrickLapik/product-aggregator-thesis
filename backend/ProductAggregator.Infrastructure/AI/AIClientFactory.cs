using System.ClientModel;
using Google.GenAI;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Options;
using OllamaSharp;
using OpenAI;
using ProductAggregator.Application.Options;

namespace ProductAggregator.Infrastructure.AI;

public interface IAIClientFactory
{
    Task<IChatClient> CreateChatClient();
    Task<IEmbeddingGenerator<string, Embedding<float>>> CreateEmbeddingGenerator();
}

public class AIClientFactory(IOptions<AIClientOptions> options) : IAIClientFactory
{
    private readonly AIClientOptions _options = options.Value;

    public async Task<IChatClient> CreateChatClient()
    {
        return _options.Chat.Provider switch
        {
            AIProviderType.Ollama => await CreateOllamaChatClientAsync(_options.Chat),
            AIProviderType.OpenAI => CreateOpenAIChatClient(_options.Chat),
            AIProviderType.Gemini => CreateGeminiChatClient(_options.Chat),
            _ => throw new ArgumentOutOfRangeException(
                nameof(_options.Chat.Provider),
                "Unknown AI provider type"
            ),
        };
    }

    public async Task<IEmbeddingGenerator<string, Embedding<float>>> CreateEmbeddingGenerator()
    {
        return _options.Embedding.Provider switch
        {
            AIProviderType.Ollama => await CreateOllamaEmbeddingGenerator(_options.Embedding),
            AIProviderType.OpenAI => CreateOpenAIEmbeddingGenerator(_options.Embedding),
            _ => throw new ArgumentOutOfRangeException(
                nameof(_options.Embedding.Provider),
                "Unknown AI provider type"
            ),
        };
    }

    private static async Task<OllamaApiClient> CreateOllamaChatClientAsync(
        ChatClientOptions options
    )
    {
        if (string.IsNullOrEmpty(options.BaseUrl))
            throw new InvalidOperationException("BaseUrl is required for Ollama provider");

        var client = new OllamaApiClient(new Uri(options.BaseUrl), options.Model);

        await foreach (var response in client.PullModelAsync(options.Model))
        {
            Console.WriteLine(
                $"{response?.Status}. Progress: {response?.Completed}/{response?.Total}"
            );
        }

        return client;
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

    private static async Task<OllamaApiClient> CreateOllamaEmbeddingGenerator(
        EmbeddingClientOptions options
    )
    {
        if (string.IsNullOrEmpty(options.BaseUrl))
            throw new InvalidOperationException("BaseUrl is required for Ollama provider");

        var client = new OllamaApiClient(new Uri(options.BaseUrl), options.Model);

        await foreach (var response in client.PullModelAsync(options.Model))
        {
            Console.WriteLine(
                $"{response?.Status}. Progress: {response?.Completed}/{response?.Total}"
            );
        }

        return client;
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

    private static IChatClient CreateGeminiChatClient(ChatClientOptions options)
    {
        if (string.IsNullOrEmpty(options.ApiKey))
            throw new InvalidOperationException("ApiKey is required for Gemini provider");

        return new Client(apiKey: options.ApiKey).AsIChatClient(options.Model);
    }
}
