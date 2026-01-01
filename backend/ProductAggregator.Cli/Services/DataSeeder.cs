using Bogus;
using Pgvector;
using ProductAggregator.Infrastructure;
using ProductAggregator.Infrastructure.Data.Entities;
using Spectre.Console;

namespace ProductAggregator.Cli.Services;

public class DataSeeder(AppDbContext context)
{
    public async Task SeedAsync(int vendorCount, int productCount)
    {
        // AnsiConsole.MarkupLine("[yellow]Starting database seed...[/]");

        // // 1. Seed Vendors
        // var vendorFaker = new Faker<VendorEF>()
        //     .RuleFor(v => v.Id, f => Guid.NewGuid())
        //     .RuleFor(v => v.Name, f => f.Company.CompanyName())
        //     .RuleFor(v => v.WebsiteUrl, f => f.Internet.Url());

        // var vendors = vendorFaker.Generate(vendorCount);
        // await context.Vendors.AddRangeAsync(vendors);
        // AnsiConsole.MarkupLine($"[green]Generated {vendorCount} vendors.[/]");

        // // 2. Seed Categories
        // var categoryFaker = new Faker<CategoryEF>()
        //     .RuleFor(c => c.Id, f => Guid.NewGuid())
        //     .RuleFor(c => c.Name, f => f.Commerce.Categories(1)[0])
        //     .RuleFor(c => c.Embedding, f => new Vector(f.Make(768, () => f.Random.Float(0, 1)).ToArray()));

        // var categories = categoryFaker.Generate(10);
        // await context.Categories.AddRangeAsync(categories);
        // AnsiConsole.MarkupLine($"[green]Generated {categories.Count} categories.[/]");

        // // 3. Seed Products
        // var productFaker = new Faker<ProductEF>()
        //     .RuleFor(p => p.Id, f => Guid.NewGuid())
        //     .RuleFor(p => p.Ean, f => f.Commerce.Ean13())
        //     .RuleFor(p => p.Meta, f => new ProductMetaEf
        //     {
        //         Origin = f.Address.Country(),
        //         Ingredients = f.Lorem.Sentence(),
        //         Allergens = f.Lorem.Word(),
        //         StorageConditionAndUse = f.Lorem.Sentence()
        //     })
        //     .RuleFor(p => p.Volume, f => new ProductVolumeEf
        //     {
        //         Amount = f.Random.Double(0.1, 10),
        //         Unit = f.PickRandom("kg", "l", "g", "ml")
        //     })
        //     .RuleFor(p => p.Nutrition, f => new ProductNutritionEf
        //     {
        //         Fat = f.Random.Double(0, 100),
        //         SaturatedFat = f.Random.Double(0, 50),
        //         Carbohydrates = f.Random.Double(0, 100),
        //         Sugars = f.Random.Double(0, 50),
        //         Fiber = f.Random.Double(0, 20),
        //         Proteins = f.Random.Double(0, 100),
        //         Salt = f.Random.Double(0, 5),
        //         Sodium = f.Random.Double(0, 2)
        //     });

        // var products = productFaker.Generate(productCount);
        
        // // Assign categories to products
        // foreach (var product in products)
        // {
        //     var randomCategories = new Faker().PickRandom(categories, 1).ToList();
        //     product.Categories.AddRange(randomCategories);
        // }

        // await context.Products.AddRangeAsync(products);
        // AnsiConsole.MarkupLine($"[green]Generated {productCount} products.[/]");

        // // 4. Seed VendorProducts
        // var vendorProductFaker = new Faker<VendorProductEF>()
        //     .RuleFor(vp => vp.Url, f => f.Internet.Url())
        //     .RuleFor(vp => vp.Sku, f => f.Commerce.Ean13())
        //     .RuleFor(vp => vp.Title, f => f.Commerce.ProductName())
        //     .RuleFor(vp => vp.Description, f => f.Commerce.ProductDescription())
        //     .RuleFor(vp => vp.Embedding, f => new Vector(f.Make(768, () => f.Random.Float(0, 1)).ToArray()));

        // var vendorProducts = new List<VendorProductEF>();
        
        // // For each product, assign it to 1-3 random vendors
        // foreach (var product in products)
        // {
        //     var randomVendors = new Faker().PickRandom(vendors, new Faker().Random.Int(1, 3)).ToList();
        //     foreach (var vendor in randomVendors)
        //     {
        //         var vp = vendorProductFaker.Generate();
        //         vp.VendorId = vendor.Id;
        //         vp.ProductId = product.Id;
        //         vp.Vendor = vendor;
        //         vp.Product = product;
        //         vendorProducts.Add(vp);
        //     }
        // }

        // await context.VendorProducts.AddRangeAsync(vendorProducts);
        // AnsiConsole.MarkupLine($"[green]Generated {vendorProducts.Count} vendor products.[/]");

        // await context.SaveChangesAsync();
        // AnsiConsole.MarkupLine("[bold green]Database seeded successfully![/]");
    }
}
