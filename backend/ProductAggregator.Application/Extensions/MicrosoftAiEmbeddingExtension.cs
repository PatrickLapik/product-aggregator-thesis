using Microsoft.Extensions.AI;
using Pgvector;

namespace ProductAggregator.Application.Extensions;

public static class MicrosoftAiEmbeddingExtension
{
    public static Vector ToPgVector(this Embedding<float> embedding)
    {
        return new(embedding.Vector);
    }
}
