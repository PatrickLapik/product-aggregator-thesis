using Microsoft.Extensions.AI;

namespace ProductAggregator.Application.Abstractions.AI;

public interface IPrompt<TRequest>
{
    IEnumerable<ChatMessage> BuildMessages(TRequest request);
}
