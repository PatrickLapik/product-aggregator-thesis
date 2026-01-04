using Npgsql.Replication;
using ProductAggregator.Domain.Abstractions;
using ProductAggregator.Domain.Common;

namespace ProductAggregator.Domain.Entities.MediaAggregate;

public class Media : AggregateRoot
{
    private Media() { }

    public Media(
        MediaId id,
        Text key,
        Text name,
        MediaSize? size = null
        )
    {
        Id = id;
        Key = key;
        Name = name;
        Size = size;
    }

    public MediaId Id { get; private set; }
    public Text Key { get; private set; }
    public Text Name { get; private set; }
    public MediaSize? Size { get; private set; }
    
    public Media SetSize(MediaSize size)
    {
        Size = size;
        return this;
    }
}