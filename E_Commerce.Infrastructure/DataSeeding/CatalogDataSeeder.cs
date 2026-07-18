using E_Commerce.Domain.Common;
using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities.Products;
using E_Commerce.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace E_Commerce.Infrastructure.DataSeeding
{
    internal class CatalogDataSeeder : IDataSeeder
    {
        private readonly StoreDbContext _dbContext;
        private readonly ILogger<CatalogDataSeeder> _logger;

        public CatalogDataSeeder(StoreDbContext dbContext , ILogger<CatalogDataSeeder> logger)
        {
            _dbContext = dbContext;
            _logger = logger;
        }

        public async Task SeedDataAsync(CancellationToken ct = default)
        {
            try
            {
                var pendingMigration = await _dbContext.Database.GetPendingMigrationsAsync(ct);
                if (pendingMigration.Any())
                {
                    await _dbContext.Database.MigrateAsync(ct);
                }

                //D:\menna-D\backend route\API\project\E_Commerce G02\E_Commerce.API\bin\Debug\net8.0\DataSeeding
                var seedRoot = Path.Combine(AppContext.BaseDirectory, "DataSeed");

                await SeedIfEmptyAsync<ProductBrand, int>(seedRoot, "brands.json", ct);
                await SeedIfEmptyAsync<ProductType, int>(seedRoot, "types.json", ct);
                await SeedIfEmptyAsync<Product, int>(seedRoot, "products.json", ct);

                var result = await _dbContext.SaveChangesAsync(ct);
                if (result > 0) _logger.LogInformation($"result {result} rows added");
                else _logger.LogInformation("DataBase Already Seeded");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An Error Occured While Data Seedind");
            }
        }

        private async Task SeedIfEmptyAsync<T,TKey>(string rootPath , string fileName , CancellationToken ct) where T :BaseEntity<TKey>
        {
            if (await _dbContext.Set<T>().AnyAsync(ct))
            {
                _logger.LogInformation("Table Already Has Data");
                return;
            }

            var filePath = Path.Combine(rootPath , fileName);
            if (!File.Exists(filePath))
            {
                _logger.LogWarning($"File {fileName} dosent exists");
                return;
            }

            using var fileStream = File.OpenRead(filePath);

            var options = new JsonSerializerOptions()
            {
                PropertyNameCaseInsensitive = true
            };
            var items = await JsonSerializer.DeserializeAsync<List<T>>(fileStream,options,ct);

            if (items?.Any() ?? false)
            {
                _dbContext.Set<T>().AddRange(items);
            }

        }
    }
}
