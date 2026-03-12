using System.ComponentModel;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ProductAggregator.Application.Abstractions;
using ProductAggregator.Domain.Common;
using ProductAggregator.Domain.Entities.VendorAggregate;
using ProductAggregator.Infrastructure.Data;
using ProductAggregator.Infrastructure.Data.Entities;
using Spectre.Console;
using Spectre.Console.Cli;

namespace ProductAggregator.Cli.Commands;

public class DeleteVendorMediaCommand(IServiceScopeFactory scopeFactory)
    : AsyncCommand<DeleteVendorMediaCommand.Settings>
{
    public class Settings : CommandSettings
    {
        [CommandOption("-v|--vendor")]
        [Description("The name of the vendor (e.g. coop)")]
        [DefaultValue("coop")]
        public string VendorName { get; set; } = "coop";

        [CommandOption("--dry-run")]
        [Description("If set, does not actually delete files")]
        [DefaultValue(false)]
        public bool DryRun { get; set; }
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
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var storage = scope.ServiceProvider.GetRequiredService<IObjectStorage>();

            var vendorNameVal = VendorName.From(settings.VendorName);

            AnsiConsole.MarkupLine($"Locating vendor [green]{settings.VendorName}[/]...");

            var vendor = await db.Vendors.FirstOrDefaultAsync(
                v => v.Name == vendorNameVal,
                cancellationToken
            );

            if (vendor is null)
            {
                AnsiConsole.MarkupLine($"[red]Vendor '{settings.VendorName}' not found.[/]");
                return 1;
            }

            AnsiConsole.MarkupLine(
                $"Found vendor: [green]{vendor.Name.Value}[/] (ID: {vendor.Id.Value})"
            );

            // Find all products for this vendor
            // Join VendorProduct -> ProductMedia -> Media
            // Note: ProductMediaEF is not a DbSet, use Set<ProductMediaEF>()

            var query = db
                .VendorProducts.Where(vp => vp.VendorId == vendor.Id)
                .Join(
                    db.Set<ProductMediaEF>(),
                    vp => vp.ProductId,
                    pm => pm.ProductId,
                    (vp, pm) => pm.MediaId
                )
                .Join(db.Media, mediaId => mediaId, m => m.Id, (mediaId, m) => m.Key);

            var keys = await query.ToListAsync(cancellationToken);

            // Deduplicate keys just in case
            var uniqueKeys = keys.Select(k => k.Value).Distinct().ToList();

            if (uniqueKeys.Count == 0)
            {
                AnsiConsole.MarkupLine("[yellow]No media found for products of this vendor.[/]");
                return 0;
            }

            AnsiConsole.MarkupLine(
                $"Found [bold]{uniqueKeys.Count}[/] unique media files to delete."
            );

            if (settings.DryRun)
            {
                AnsiConsole.MarkupLine("[yellow]Dry run enabled. No files will be deleted.[/]");
                foreach (var k in uniqueKeys.Take(10))
                {
                    AnsiConsole.WriteLine($"Would delete: {k}");
                }
                if (uniqueKeys.Count > 10)
                    AnsiConsole.WriteLine($"... and {uniqueKeys.Count - 10} more.");
                return 0;
            }

            if (!AnsiConsole.Confirm("Are you sure you want to delete these files from S3?"))
            {
                AnsiConsole.MarkupLine("[red]Aborted.[/]");
                return 0;
            }

            var bucketName = "product-aggregator";

            await AnsiConsole
                .Progress()
                .StartAsync(async ctx =>
                {
                    var task = ctx.AddTask($"[green]Deleting files...[/]");
                    task.MaxValue = uniqueKeys.Count;

                    foreach (var key in uniqueKeys)
                    {
                        try
                        {
                            await storage.DeleteAsync(bucketName, key);
                            task.Increment(1);
                        }
                        catch (Exception ex)
                        {
                            // Log error but continue
                            AnsiConsole.WriteLine($"Error deleting {key}: {ex.Message}");
                        }
                    }
                });

            AnsiConsole.MarkupLine("[green]Operation completed.[/]");
            return 0;
        }
        catch (Exception ex)
        {
            AnsiConsole.WriteException(ex);
            return 1;
        }
    }
}
