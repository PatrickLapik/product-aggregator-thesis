namespace ProductAggregator.Application.Abstractions;

public interface IObjectStorage
{
    Task UploadAsync(string bucket, string key, Stream data);
    Task DeleteAsync(string bucket, string key);
    Task DeleteBatch(string bucket, List<string> keys);
}
