namespace ProductAggregator.Domain.Abstractions.AI;

public interface IPrompt<TRequest>
{
    string SystemInstructions { get; }
    string BuildUserPrompt(TRequest request);
}