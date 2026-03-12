using Microsoft.Extensions.Configuration;
using System.Reflection;
using Microsoft.Extensions.DependencyInjection;
using ProductAggregator.Cli.Commands;
using ProductAggregator.Cli.Infrastructure;
using ProductAggregator.Cli.Services;
using ProductAggregator.Infrastructure;
using Spectre.Console.Cli;

var services = new ServiceCollection();

// Configuration
var environmentName = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Development";
var builder = new ConfigurationBuilder()
    .SetBasePath(Directory.GetCurrentDirectory())
    .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
    .AddJsonFile($"appsettings.{environmentName}.json", optional: true)
    .AddEnvironmentVariables();

if (environmentName == "Development")
{
    builder.AddUserSecrets(Assembly.GetExecutingAssembly());
}

var configuration = builder.Build();

services.AddSingleton<IConfiguration>(configuration);

// Infrastructure
var connectionString =
    configuration.GetConnectionString("DefaultConnection")
    ?? "Host=localhost;Port=5432;Database=aggregator;Username=admin;Password=password";

services.AddInfrastructure(connectionString);

// Services
services.AddScoped<DataSeeder>();

// Spectre.Console
var registrar = new TypeRegistrar(services);
var app = new CommandApp(registrar);

app.Configure(config =>
{
    config.AddCommand<SeedCommand>("seed").WithDescription("Seeds the database with fake data.");
    config
        .AddCommand<DeleteVendorMediaCommand>("delete-vendor-media")
        .WithDescription("Deletes S3 media for a specific vendor's products.");
});

return await app.RunAsync(args);
