    using ShopDev.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ShopDev.Persistence.Seeders
{
    /// <summary>
    /// Seeds ProductCategory mappings based on SdProductSeeder and CategorySeeder
    /// Product IDs: 1-60 (Electronics: 1-24, Food: 25-42, Fashion: 43-54, Services: 55-57)
    /// </summary>
    public static class ProductCategorySeeder
    {
        public static async Task SeedProductCategoriesAsync(AppDbContext context)
        {
            // Check if product categories already exist
            if (context.ProductCategories.Any())
                return;

            var now = DateTime.UtcNow;
            var productCategories = new List<ProductCategory>();

            // Get all categories from database
            var categories = await context.Categories.ToListAsync();

            if (!categories.Any())
            {
                throw new InvalidOperationException(
                    "❌ Categories must be seeded before ProductCategories. Please seed CategorySeeder first.");
            }

            // Category lookup dictionary
            var categoryMap = CreateCategoryMap(categories);

            // ==================== ELECTRONICS PRODUCTS (IDs 1-24) ====================
            
            // Product 1: Oculus Quest 2 VR Headset → Gaming
            AddMapping(1, "electronics-gaming", productCategories, categoryMap, now);
            
            // Product 2: Nintendo Switch → Gaming
            AddMapping(2, "electronics-gaming", productCategories, categoryMap, now);
            
            // Product 3: Xiaomi WiFi Repeater → Audio & Video (or Electronics root)
            AddMapping(3, "electronics-audio-video", productCategories, categoryMap, now, "electronics");
            
            // Product 4: AMD Ryzen 7 → Computing
            AddMapping(4, "electronics-computing", productCategories, categoryMap, now);
            
            // Product 5: Aorus Radeon GPU → Computing
            AddMapping(5, "electronics-computing", productCategories, categoryMap, now);
            
            // Product 6: Xbox Series X → Gaming
            AddMapping(6, "electronics-gaming", productCategories, categoryMap, now);
            
            // Product 7: Logi Keyboard → Gaming (peripherals)
            AddMapping(7, "electronics-gaming", productCategories, categoryMap, now);
            
            // Product 8: ARTLINE Overlord PC → Gaming
            AddMapping(8, "electronics-gaming", productCategories, categoryMap, now);
            
            // Product 9: ARTLINE Samurai PC → Gaming
            AddMapping(9, "electronics-gaming", productCategories, categoryMap, now);
            
            // Product 10: PlayStation 5 → Gaming
            AddMapping(10, "electronics-gaming", productCategories, categoryMap, now);
            
            // Product 11: SteamDeck → Gaming
            AddMapping(11, "electronics-gaming", productCategories, categoryMap, now);
            
            // Product 12: A4 Gaming Keyboard → Gaming
            AddMapping(12, "electronics-gaming", productCategories, categoryMap, now);
            
            // Product 13: Triple Camera Security → Audio & Video
            AddMapping(13, "electronics-audio-video", productCategories, categoryMap, now, "electronics");
            
            // Product 14: iPhone 13 Pro Max Silver → Mobile Devices
            AddMapping(14, "electronics-mobile", productCategories, categoryMap, now);
            
            // Product 15: Reference Monitor Speakers → Audio & Video
            AddMapping(15, "electronics-audio-video", productCategories, categoryMap, now, "electronics");
            
            // Product 16: CPU Cooler → Computing
            AddMapping(16, "electronics-computing", productCategories, categoryMap, now);
            
            // Product 17: Smart Watches → Wearables
            AddMapping(17, "electronics-wearables", productCategories, categoryMap, now);
            
            // Product 18: iPhone 12 Pro Max → Mobile Devices
            AddMapping(18, "electronics-mobile", productCategories, categoryMap, now);
            
            // Product 19: iPhone 13 Pro Max Gold → Mobile Devices
            AddMapping(19, "electronics-mobile", productCategories, categoryMap, now);
            
            // Product 20: HTC VIVE Pro 2 → Wearables (VR)
            AddMapping(20, "electronics-wearables", productCategories, categoryMap, now);
            // Also add to Gaming as alternative
            AddMapping(20, "electronics-gaming", productCategories, categoryMap, now);
            
            // Product 21: Samsung Monitor → Audio & Video
            AddMapping(21, "electronics-audio-video", productCategories, categoryMap, now, "electronics");
            
            // Product 22: HiPad Tablet → Mobile Devices
            AddMapping(22, "electronics-mobile", productCategories, categoryMap, now);
            
            // Product 23: Drone Camera → Audio & Video
            AddMapping(23, "electronics-audio-video", productCategories, categoryMap, now, "electronics");
            
            // Product 24: Acer Laptop → Computing
            AddMapping(24, "electronics-computing", productCategories, categoryMap, now);

            // ==================== FOOD & BEVERAGES PRODUCTS (IDs 25-42) ====================
            
            // Product 25: Egoiste Coffee → Beverages
            AddMapping(25, "food-beverages", productCategories, categoryMap, now);
            // Also add to Organic
            AddMapping(25, "food-organic", productCategories, categoryMap, now);
            
            // Product 26: Coca Cola → Beverages
            AddMapping(26, "food-beverages", productCategories, categoryMap, now);
            
            // Product 27: Spry Gum → Snacks
            AddMapping(27, "food-snacks", productCategories, categoryMap, now);
            
            // Product 28: Monster Energy → Beverages
            AddMapping(28, "food-beverages", productCategories, categoryMap, now);
            
            // Product 29: Evian Water → Beverages
            AddMapping(29, "food-beverages", productCategories, categoryMap, now);
            
            // Product 30: Shweppes Lemon → Beverages
            AddMapping(30, "food-beverages", productCategories, categoryMap, now);
            
            // Product 31: Dolce Gusto Coffee → Beverages
            AddMapping(31, "food-beverages", productCategories, categoryMap, now);
            
            // Product 32: BeGood Quinoa → Pantry
            AddMapping(32, "food-pantry", productCategories, categoryMap, now);
            // Also add to Organic
            AddMapping(32, "food-organic", productCategories, categoryMap, now);
            
            // Product 33: Nordic Oats → Pantry
            AddMapping(33, "food-pantry", productCategories, categoryMap, now);
            // Also add to Organic
            AddMapping(33, "food-organic", productCategories, categoryMap, now);
            
            // Product 34: Jacobs Coffee → Beverages
            AddMapping(34, "food-beverages", productCategories, categoryMap, now);
            // Also add to Organic
            AddMapping(34, "food-organic", productCategories, categoryMap, now);
            
            // Product 35: Olive Oil → Pantry
            AddMapping(35, "food-pantry", productCategories, categoryMap, now);
            // Also add to Organic
            AddMapping(35, "food-organic", productCategories, categoryMap, now);
            
            // Product 36: Strawberry Jam → Pantry
            AddMapping(36, "food-pantry", productCategories, categoryMap, now);
            
            // Product 37: Skittles → Snacks
            AddMapping(37, "food-snacks", productCategories, categoryMap, now);
            
            // Product 38: Jelly Beans → Snacks
            AddMapping(38, "food-snacks", productCategories, categoryMap, now);
            
            // Product 39: M&M Peanut → Snacks
            AddMapping(39, "food-snacks", productCategories, categoryMap, now);
            
            // Product 40: Guylian Chocolate → Snacks
            AddMapping(40, "food-snacks", productCategories, categoryMap, now);
            
            // Product 41: Chocolat Truffles → Snacks
            AddMapping(41, "food-snacks", productCategories, categoryMap, now);
            
            // Product 42: Ferrero Rocher → Snacks
            AddMapping(42, "food-snacks", productCategories, categoryMap, now);

            // ==================== FASHION PRODUCTS (IDs 43-54) ====================
            
            // Product 43: Levis Backpack → Accessories
            AddMapping(43, "fashion-accessories", productCategories, categoryMap, now);
            
            // Product 44: SNSY Sandals → Footwear
            AddMapping(44, "fashion-footwear", productCategories, categoryMap, now);
            
            // Product 45: Levis Hoodie → Clothing
            AddMapping(45, "fashion-clothing", productCategories, categoryMap, now);
            
            // Product 46: Traum Hat → Accessories
            AddMapping(46, "fashion-accessories", productCategories, categoryMap, now);
            
            // Product 47: Umbrella → Accessories
            AddMapping(47, "fashion-accessories", productCategories, categoryMap, now);
            
            // Product 48: Puma Backpack → Accessories
            AddMapping(48, "fashion-accessories", productCategories, categoryMap, now);
            
            // Product 49: Black Sneakers → Footwear
            AddMapping(49, "fashion-footwear", productCategories, categoryMap, now);
            
            // Product 50: Crocs Unicorn → Footwear
            AddMapping(50, "fashion-footwear", productCategories, categoryMap, now);
            
            // Product 51: Puma Crossbody → Accessories
            AddMapping(51, "fashion-accessories", productCategories, categoryMap, now);
            
            // Product 52: Yumi Backpack → Accessories
            AddMapping(52, "fashion-accessories", productCategories, categoryMap, now);
            
            // Product 53: Guess Bag → Accessories
            AddMapping(53, "fashion-accessories", productCategories, categoryMap, now);
            
            // Product 54: Parfois Backpack → Accessories
            AddMapping(54, "fashion-accessories", productCategories, categoryMap, now);

            // ==================== SERVICES PRODUCTS (IDs 55-57) ====================
            
            // Product 55: UPS Shipping → Shipping & Delivery
            AddMapping(55, "services-shipping", productCategories, categoryMap, now);
            
            // Product 56: Gift Cards → Gift Services
            AddMapping(56, "services-gifts", productCategories, categoryMap, now);
            
            // Product 57: Sustainable Packaging → Packaging
            AddMapping(57, "services-packaging", productCategories, categoryMap, now, "services");

            // Remove duplicates (keep first occurrence)
            var uniqueProductCategories = productCategories
                .GroupBy(pc => new { pc.ProductId, pc.CategoryId })
                .Select(g => g.First())
                .ToList();

            Log.Information($"   📊 Seeding {uniqueProductCategories.Count} product-category mappings");

            // Add all product categories to context
            await context.ProductCategories.AddRangeAsync(uniqueProductCategories);
            await context.SaveChangesAsync();
        }

        /// <summary>
        /// Creates a dictionary for fast category lookup by slug
        /// </summary>
        private static Dictionary<string, long> CreateCategoryMap(List<Category> categories)
        {
            var map = new Dictionary<string, long>();
            
            foreach (var category in categories)
            {
                if (!string.IsNullOrEmpty(category.Slug))
                {
                    map[category.Slug] = category.Id;
                }
            }
            
            return map;
        }

        /// <summary>
        /// Adds a product-category mapping if the category exists
        /// </summary>
        private static void AddMapping(
            long productId, 
            string categorySlug, 
            List<ProductCategory> productCategories, 
            Dictionary<string, long> categoryMap, 
            DateTime now,
            string? fallbackSlug = null)
        {
            if (categoryMap.TryGetValue(categorySlug, out var categoryId))
            {
                productCategories.Add(new ProductCategory
                {
                    ProductId = productId,
                    CategoryId = categoryId,
                    CreatedAt = now,
                    UpdatedAt = now
                });
            }
            else if (!string.IsNullOrEmpty(fallbackSlug) && categoryMap.TryGetValue(fallbackSlug, out var fallbackId))
            {
                // Use fallback category if primary doesn't exist
                productCategories.Add(new ProductCategory
                {
                    ProductId = productId,
                    CategoryId = fallbackId,
                    CreatedAt = now,
                    UpdatedAt = now
                });
            }
        }

        /// <summary>
        /// Logging helper
        /// </summary>
        private static class Log
        {
            public static void Information(string message)
            {
                System.Console.WriteLine($"   ℹ️  {message}");
            }
        }
    }
}
