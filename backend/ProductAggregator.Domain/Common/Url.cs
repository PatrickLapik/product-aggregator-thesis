using Vogen;

namespace ProductAggregator.Domain.Common;

[ValueObject<string>]
public readonly partial struct Url
{
    private static Validation Validate(string url)
    {
        if (string.IsNullOrWhiteSpace(url))
            return Validation.Invalid("URL cannot be empty");

        if (!Uri.TryCreate(url, UriKind.Absolute, out var uri))
            return Validation.Invalid("Invalid URL format");

        if (uri.Scheme != "http" && uri.Scheme != "https")
            return Validation.Invalid("URL must use http or https");

        return Validation.Ok;
    }
    
    private static string NormalizeInput(string url) => url.Trim().TrimEnd('/');
}