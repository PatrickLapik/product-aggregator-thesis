using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using ProductAggregator.Application.Abstractions;
using ProductAggregator.Application.Abstractions.Services;
using Shipwreck.Phash;
using Shipwreck.Phash.Imaging;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
using SixLabors.ImageSharp.Processing;

namespace ProductAggregator.Application.Services;

public class ImageComparisonService(
    IMediaSourceClient mediaSourceClient,
    IMemoryCache memoryCache,
    ILogger<ImageComparisonService> logger
) : IImageComparisonService
{
    private readonly IMediaSourceClient _mediaSourceClient = mediaSourceClient;
    private readonly IMemoryCache _memoryCache = memoryCache;
    private readonly ILogger<ImageComparisonService> _logger = logger;

    public async Task<float?> ByPhashAndColorSim(string imageUrl1, string imageUrl2)
    {
        try
        {
            var image1Properties =
                await GetImagePropertiesFromCacheOrCompute(imageUrl1)
                ?? throw new InvalidOperationException(
                    "Failed to compute image properties for imageUrl1"
                );
            var image2Properties =
                await GetImagePropertiesFromCacheOrCompute(imageUrl2)
                ?? throw new InvalidOperationException(
                    "Failed to compute image properties for imageUrl2"
                );

            var structuralSimilarity = GetStructuralSimilarity(
                image1Properties.Phash,
                image2Properties.Phash
            );

            var colorSimilarity = GetColorSimilarity(
                image1Properties.AverageColor,
                image2Properties.AverageColor
            );

            return (structuralSimilarity * 0.7f) + (colorSimilarity * 0.3f);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while comparing images");
            return null;
        }
    }

    private Task<ImageProperties?> GetImagePropertiesFromCacheOrCompute(string url)
    {
        var cacheKey = $"ImageProperties:{url}";

        return _memoryCache.GetOrCreateAsync(
            cacheKey,
            async entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromDays(1);

                var download = await _mediaSourceClient.DownloadAsync(url);
                await using (download.Stream)
                {
                    using var imageSharp = await Image.LoadAsync<Rgba32>(download.Stream);
                    using var grayscale = imageSharp.CloneAs<L8>();

                    return new ImageProperties
                    {
                        AverageColor = GetAverageColor(imageSharp),
                        Phash = GetHashFromStream(grayscale),
                    };
                }
            }
        );
    }

    private static float GetColorSimilarity(Rgba32 avgColor1, Rgba32 avgColor2)
    {
        var distance = Math.Sqrt(
            Math.Pow(avgColor1.R - avgColor2.R, 2)
                + Math.Pow(avgColor1.G - avgColor2.G, 2)
                + Math.Pow(avgColor1.B - avgColor2.B, 2)
        );

        return 1.0f - (float)(distance / 441.67);
    }

    private static Rgba32 GetAverageColor(Image<Rgba32> image)
    {
        using var clonedImage = image.Clone(x =>
            x.Resize(new ResizeOptions { Mode = ResizeMode.Max, Size = new Size(128, 128) })
        );

        long r = 0,
            g = 0,
            b = 0;

        int totalPixels = clonedImage.Width * clonedImage.Height;

        clonedImage.ProcessPixelRows(accessor =>
        {
            for (int y = 0; y < accessor.Height; y++)
            {
                var row = accessor.GetRowSpan(y);
                for (int x = 0; x < row.Length; x++)
                {
                    r += row[x].R;
                    g += row[x].G;
                    b += row[x].B;
                }
            }
        });

        return new Rgba32(
            (byte)(r / totalPixels),
            (byte)(g / totalPixels),
            (byte)(b / totalPixels)
        );
    }

    private static float GetStructuralSimilarity(Digest phash1, Digest phash2)
    {
        return ImagePhash.GetCrossCorrelation(phash1, phash2);
    }

    private static Digest GetHashFromStream(Image<L8> image)
    {
        var byteImage = new ImageSharpByteImage(image);

        return ImagePhash.ComputeDigest(byteImage);
    }
}

public class ImageProperties
{
    public Rgba32 AverageColor { get; set; }
    public required Digest Phash { get; set; }
}

public class ImageSharpByteImage(Image<L8> image) : IByteImage
{
    private readonly Image<L8> _image = image;
    public int Width => _image.Width;
    public int Height => _image.Height;

    public byte this[int x, int y] => _image[x, y].PackedValue;
}
