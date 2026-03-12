using Amazon.S3;
using Amazon.S3.Model;
using ProductAggregator.Application.Abstractions;

namespace ProductAggregator.Infrastructure.Services.ObjectStorages;

public class R2ObjectStorage(IAmazonS3 s3) : IObjectStorage
{
    private readonly IAmazonS3 _s3 = s3;

    public async Task UploadAsync(string bucket, string key, Stream data)
    {
        await _s3.PutObjectAsync(
            new PutObjectRequest
            {
                BucketName = bucket,
                Key = key,
                InputStream = data,
                DisablePayloadSigning = true,
            }
        );
    }

    public async Task DeleteAsync(string bucket, string key)
    {
        await _s3.DeleteObjectAsync(bucket, key);
    }

    public async Task DeleteBatch(string bucket, List<string> keys)
    {
        var batches = keys.Chunk(1000);

        foreach (var batch in batches)
        {
            var request = new DeleteObjectsRequest
            {
                BucketName = bucket,
                Objects = batch.Select(k => new KeyVersion { Key = k }).ToList(),
            };

            var response = await _s3.DeleteObjectsAsync(request);

            if (response.DeleteErrors.Count != 0)
            {
                foreach (var error in response.DeleteErrors)
                    Console.WriteLine($"Failed to delete {error.Key}: {error.Message}");
            }
        }
    }
}
