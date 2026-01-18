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
}
