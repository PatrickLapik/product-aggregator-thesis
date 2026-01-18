using System.ComponentModel;
using Microsoft.Extensions.DependencyInjection;
using ProductAggregator.Cli.Services;
using Spectre.Console;
using Spectre.Console.Cli;

namespace ProductAggregator.Cli.Commands;

public class SeedCommand(IServiceScopeFactory scopeFactory) : AsyncCommand<SeedCommand.Settings>
{
    public class Settings : CommandSettings
    {
        [CommandOption("-v|--vendors")]
        [DefaultValue(10)]
        [Description("Number of vendors to generate")]
        public int Vendors { get; set; }

        [CommandOption("-p|--products")]
        [DefaultValue(50)]
        [Description("Number of products to generate")]
        public int Products { get; set; }
    }

    public override async Task<int> ExecuteAsync(
        CommandContext context,
        Settings settings,
        CancellationToken cancellationToken
    )
    {
        try
        {
            using var scope = scopeFactory.CreateScope();
            var seeder = scope.ServiceProvider.GetRequiredService<DataSeeder>();
            await seeder.SeedAsync(settings.Vendors, settings.Products);
            return 0;
        }
        catch (Exception ex)
        {
            AnsiConsole.WriteException(ex);
            return 1;
        }
    }
}
