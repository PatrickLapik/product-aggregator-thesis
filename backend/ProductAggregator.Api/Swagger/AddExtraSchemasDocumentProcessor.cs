using NJsonSchema;
using NJsonSchema.Generation;
using NSwag.Generation.Processors;
using NSwag.Generation.Processors.Contexts;
using ProductAggregator.Infrastructure.BackgroundServices;

namespace ProductAggregator.Api.Swagger;

public class AddExtraSchemasDocumentProcessor : IDocumentProcessor
{
    public void Process(DocumentProcessorContext context)
    {
        var schema = JsonSchema.FromType<VendorProductRecieved>();
        context.Document.Components.Schemas["VendorProductRecieved"] = schema;
    }
}
