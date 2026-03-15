using ProductAggregator.Application.Abstractions;
using ProductAggregator.Application.Abstractions.Services;
using Shipwreck.Phash;
using Shipwreck.Phash.Imaging;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;

namespace ProductAggregator.Application.Services;

public class ImageComparisonService(IMediaSourceClient mediaSourceClient) : IImageComparisonService
{
    private readonly IMediaSourceClient _mediaSourceClient = mediaSourceClient;

    public async Task<float> ByPHash(string imageUrl1, string imageUrl2)
    {
        var image1 = await _mediaSourceClient.DownloadAsync(imageUrl1);
        var image2 = await _mediaSourceClient.DownloadAsync(imageUrl2);

        return ImagePhash.GetCrossCorrelation(
            GetHashFromStream(image1.Stream),
            GetHashFromStream(image2.Stream)
        );
    }

    private static Digest GetHashFromStream(Stream imageStream)
    {
        // 1. Reset stream position if it has been read before
        if (imageStream.CanSeek)
            imageStream.Position = 0;

        // 2. Load the image into ImageSharp's 8-bit grayscale format
        using var image = Image.Load<L8>(imageStream);

        // 3. Wrap it in our bridge class (defined in previous step)
        var byteImage = new ImageSharpByteImage(image);

        // 4. Return the pHash digest
        return ImagePhash.ComputeDigest(byteImage);
    }
}

public class ImageSharpByteImage(Image<L8> image) : IByteImage
{
    private readonly Image<L8> _image = image;
    public int Width => _image.Width;
    public int Height => _image.Height;
    public byte this[int x, int y] => _image[x, y].PackedValue;
}
