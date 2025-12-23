using ProductAggregator.Domain.Abstractions;
using ProductAggregator.Domain.Common;

namespace ProductAggregator.Domain.Entities.MediaAggregate;

public class Media : IAggregateRoot
{
    private Media() { }

    public Media(MediaId id, Url url)
    {
        Id = id;
        Url = url;
    }

    public MediaId Id { get; private set; } = null!;
    public Url Url { get; private set; }
}