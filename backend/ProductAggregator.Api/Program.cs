using System.Text.Json;
using System.Text.Json.Serialization;
using FastEndpoints;
using FastEndpoints.Swagger;
using Microsoft.EntityFrameworkCore;
using ProductAggregator.Api.Accessors;
using ProductAggregator.Api.Middleware;
using ProductAggregator.Api.Swagger;
using ProductAggregator.Application;
using ProductAggregator.Infrastructure;
using ProductAggregator.Infrastructure.Data;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder
    .Services.AddFastEndpoints()
    .AddResponseCaching()
    .SwaggerDocument(o =>
    {
        o.DocumentSettings = s =>
        {
            s.DocumentName = "v1";
            s.Title = "Product Aggregator API";
            s.Description = "Includes RabbitMQ message schemas for reference.";
            s.SchemaSettings.GenerateEnumMappingDescription = true;
            s.SchemaSettings.SchemaNameGenerator = new DisplayNameSchemaNameGenerator();
            s.MarkNonNullablePropsAsRequired();

            // s.DocumentProcessors.Add(new AddExtraSchemasDocumentProcessor());
        };
        o.ExcludeNonFastEndpoints = true;
    });

builder.Services.ConfigureHttpJsonOptions(o =>
{
    o.SerializerOptions.Converters.Add(new JsonStringEnumConverter());
    o.SerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
});

var connectionString =
    builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

builder.Services.AddApplication();
builder.Services.AddInfrastructure(connectionString);
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

builder.Services.AddScoped<ICartCookieAccessor, CartCookieAccessor>();

builder.Services.AddCors(o =>
{
    o.AddDefaultPolicy(p =>
    {
        var allowedOrigins = builder
            .Configuration.GetSection("Cors")
            .GetSection("AllowedOrigins")
            .Get<string[]>();

        allowedOrigins ??= [];

        p.WithOrigins(allowedOrigins).AllowAnyHeader().AllowCredentials().AllowAnyMethod();
    });
});

if (builder.Environment.IsDevelopment())
{
    builder.Configuration.AddUserSecrets<Program>();
}

var app = builder.Build();

app.UseCors();

app.UseResponseCaching();

await using var scope = app.Services.CreateAsyncScope();

var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

await db.Database.MigrateAsync();

app.UseFastEndpoints(c =>
{
    c.Endpoints.RoutePrefix = "api";
});

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseOpenApi(c => c.Path = "openapi/{documentName}.json");
    app.MapScalarApiReference();
}

app.UseExceptionHandler();

app.UseHttpsRedirection();

app.Run();
