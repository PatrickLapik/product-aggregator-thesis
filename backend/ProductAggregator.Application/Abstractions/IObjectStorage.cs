namespace ProductAggregator.Application.Abstractions;

public interface IObjectStorage
{
    Task UploadAsync(string bucket, string key, Stream data);
}
