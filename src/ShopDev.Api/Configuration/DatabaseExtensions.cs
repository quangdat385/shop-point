using Microsoft.EntityFrameworkCore;
using ShopDev.Persistence;
using Serilog;
using ShopDev.Persistence.Seeders;

namespace ShopDev.Api.Configuration
{
    public static class DatabaseExtensions
    {
        public static IServiceCollection AddDatabaseConfiguration(this IServiceCollection services, IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? "Server=localhost;Port=3306;Database=myshopdb;User=root;Password=123456Example@;SslMode=None;";
            // Thêm dòng này nếu chưa có
            services.AddDbContextFactory<AppDbContext>(options =>
                options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString))
            );
            return services;
        }

        public static async Task<IApplicationBuilder> UseDatabaseMigrationAndSeeding(this IApplicationBuilder app)
        {
            using (var scope = app.ApplicationServices.CreateScope())
            {
                var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                var configuration = scope.ServiceProvider.GetRequiredService<IConfiguration>();
                try
                {
                    if (dbContext.Database.CanConnect())
                    {
                        Log.Information("✅ Database connection successful.");

                        // Check pending migrations
                        var pendingMigrations = await dbContext.Database.GetPendingMigrationsAsync();
                        if (pendingMigrations.Any())
                        {
                            Log.Warning("⚠️ Pending migrations detected: {Migrations}", string.Join(", ", pendingMigrations));
                            // await dbContext.Database.MigrateAsync(); // Uncomment to auto-migrate
                        }

                        // Seed data in correct order
                        Log.Information("🌱 Starting data seeding...");
                        
                        // 1. Seed User Roles
                        await UserRoleSeeder.SeedUserRolesAsync(dbContext);
                        Log.Information("   ✅ User Roles seeded");

                        // 2. Seed Permissions
                        await PermissionSeeder.SeedPermissionsAsync(dbContext);
                        Log.Information("   ✅ Permissions seeded");

                        // 3. Seed Role-Permission Mapping
                        await RolePermissionSeeder.SeedRolePermissionsAsync(dbContext);
                        Log.Information("   ✅ Role-Permission mappings seeded");
                        await UserSeeder.SeedUsersAsync(dbContext, configuration);

                        // 4. Seed Categories (must be before ProductCategory)
                        await CategorySeeder.SeedCategoriesAsync(dbContext);
                        Log.Information("   ✅ Categories seeded");

                        // 5. Seed Products (must be before ProductCategory)
                        await SdProductSeeder.SeedSdProductsAsync(dbContext);
                        Log.Information("   ✅ Products seeded");

                        // 6. Seed Product Categories (depends on Products & Categories)
                        await ProductCategorySeeder.SeedProductCategoriesAsync(dbContext);
                        Log.Information("   ✅ Product Categories seeded");

                        // 7. Seed SKUs (depends on Products) - MUST complete before SKU Inventories
                        await SkuSeeder.SeedSkuDataAsync(dbContext);
                        Log.Information("   ✅ SKUs seeded");

                        // Clear change tracker to avoid tracking conflicts with alternate keys (SkuNo)
                        dbContext.ChangeTracker.Clear();

                        // 8. Seed ProductSku 
                        await ProductSkuSeeder.SeedProductSkusAsync(dbContext);
                        Log.Information("   ✅ Product SKUs seeded");

                        // 9. Seed ProductMedia
                        await ProductMediaSeeder.SeedProductMediaAsync(dbContext);
                        Log.Information("   ✅ Product Media seeded");

                        // 10. Seed Locations (prerequisite for SkuInventories)
                        await LocationSeeder.SeedLocationsAsync(dbContext);
                        Log.Information("   ✅ Locations seeded");

                        // 11. Seed ProductLocation
                        await ProductLocationSeeder.SeedProductLocationsAsync(dbContext);
                        Log.Information("   ✅ Product Locations seeded");

                        // 12. Seed SkuMedia
                        await SkuMediaSeeder.SeedSkuMediaAsync(dbContext);
                        Log.Information("   ✅ SKU Media seeded");

                        // Clear change tracker again before SKU Inventories
                        dbContext.ChangeTracker.Clear();

                        // 13. Seed SKU Inventories (MUST be after SKUs and Locations are complete)
                        await SkuInventoriesSeeder.SeedSkuInventoriesAsync(dbContext);
                        Log.Information("   ✅ SKU Inventories seeded");

                        // 14. Seed Brand data if needed
                        await BrandSeeder.SeedBrandsAsync(dbContext);
                        Log.Information("   ✅ Brands seeded");

                        // 15. Seed Product-Sold data if needed
                        await ProductSoldSeeder.SeedProductSoldAsync(dbContext);
                        Log.Information("   ✅ Products Sold seeded");

                        // Clear change tracker before Inventory seeding
                        dbContext.ChangeTracker.Clear();

                        // 16. Seed Inventory Transactions if needed
                        await InventorySeeder.SeedInventoryAsync(dbContext);
                        Log.Information("   ✅ Inventory Transactions seeded");

                        Log.Information("✅ Data seeding completed successfully.");
                    }
                    else
                    {
                        Log.Error("❌ Database connection failed.");
                    }
                }
                catch (Exception ex)
                {
                    Log.Error(ex, "❌ Database error occurred during seeding.");
                    throw;
                }
            }

            return app;
        }
    }
}
