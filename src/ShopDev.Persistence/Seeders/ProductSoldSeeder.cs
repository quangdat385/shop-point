using ShopDev.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using ShopDev.Persistence;

namespace ShopDev.Persistence.Seeders
{
    /// <summary>
    /// Seeds ProductSold data - Tracks sales quantities for each product
    /// Total: 57 product sale records (one per product from SdProductSeeder)
    /// </summary>
    public static class ProductSoldSeeder
    {
        public static async Task SeedProductSoldAsync(AppDbContext context)
        {
            // Check if product sold records already exist
            if (context.ProductSolds.Any())
                return;

            // Ensure products exist first
            var products = await context.SdProducts.ToListAsync();
            if (products.Count == 0)
                return;

            var now = DateTime.UtcNow;
            var productSoldRecords = new List<ProductSold>();

            // ==================== ELECTRONICS SALES (IDs 1-24) ====================
            productSoldRecords.Add(CreateProductSold(1, 1, 45, now));      // Oculus Quest 2
            productSoldRecords.Add(CreateProductSold(2, 2, 78, now));      // Nintendo Switch
            productSoldRecords.Add(CreateProductSold(3, 3, 156, now));     // Xiaomi WiFi Repeater
            productSoldRecords.Add(CreateProductSold(4, 4, 234, now));     // AMD Ryzen 7
            productSoldRecords.Add(CreateProductSold(5, 5, 89, now));      // Gigabyte Aorus GPU
            productSoldRecords.Add(CreateProductSold(6, 6, 67, now));      // Xbox Series X
            productSoldRecords.Add(CreateProductSold(7, 7, 412, now));     // Logitech Keyboard
            productSoldRecords.Add(CreateProductSold(8, 8, 12, now));      // ARTLINE Overlord PC
            productSoldRecords.Add(CreateProductSold(9, 9, 8, now));       // ARTLINE Samurai PC
            productSoldRecords.Add(CreateProductSold(10, 10, 56, now));    // PlayStation 5
            productSoldRecords.Add(CreateProductSold(11, 11, 34, now));    // SteamDeck
            productSoldRecords.Add(CreateProductSold(12, 12, 189, now));   // A4 Gaming Keyboard
            productSoldRecords.Add(CreateProductSold(13, 13, 43, now));    // Security Camera System
            productSoldRecords.Add(CreateProductSold(14, 14, 28, now));    // iPhone 13 Pro Max
            productSoldRecords.Add(CreateProductSold(15, 15, 23, now));    // Klipsch Speakers
            productSoldRecords.Add(CreateProductSold(16, 16, 76, now));    // Cooler Master CPU Cooler
            productSoldRecords.Add(CreateProductSold(17, 17, 198, now));   // Smart Watches
            productSoldRecords.Add(CreateProductSold(18, 18, 19, now));    // iPhone 12 Pro Max
            productSoldRecords.Add(CreateProductSold(19, 19, 31, now));    // iPhone 13 Pro Max Gold
            productSoldRecords.Add(CreateProductSold(20, 20, 15, now));    // HTC VIVE Pro 2
            productSoldRecords.Add(CreateProductSold(21, 21, 37, now));    // Samsung Odyssey G9
            productSoldRecords.Add(CreateProductSold(22, 22, 93, now));    // HiPad Max Tablet
            productSoldRecords.Add(CreateProductSold(23, 23, 54, now));    // Quadcopter UAV Drone
            productSoldRecords.Add(CreateProductSold(24, 24, 67, now));    // Acer GVB708 Laptop

            // ==================== FOOD & BEVERAGES SALES (IDs 25-42) ====================
            productSoldRecords.Add(CreateProductSold(25, 25, 512, now));   // Egoiste Coffee
            productSoldRecords.Add(CreateProductSold(26, 26, 1245, now));  // Coca Cola
            productSoldRecords.Add(CreateProductSold(27, 27, 834, now));   // Spry Gum
            productSoldRecords.Add(CreateProductSold(28, 28, 623, now));   // Monster Energy
            productSoldRecords.Add(CreateProductSold(29, 29, 892, now));   // Evian Water
            productSoldRecords.Add(CreateProductSold(30, 30, 456, now));   // Schweppes Lemon
            productSoldRecords.Add(CreateProductSold(31, 31, 378, now));   // Dolce Gusto Cappuccino
            productSoldRecords.Add(CreateProductSold(32, 32, 267, now));   // BeGood Quinoa
            productSoldRecords.Add(CreateProductSold(33, 33, 445, now));   // Nordic Oats
            productSoldRecords.Add(CreateProductSold(34, 34, 589, now));   // Jacobs Coffee
            productSoldRecords.Add(CreateProductSold(35, 35, 198, now));   // Goodwill Olive Oil
            productSoldRecords.Add(CreateProductSold(36, 36, 123, now));   // Pergale Jam
            productSoldRecords.Add(CreateProductSold(37, 37, 765, now));   // Skittles Candy
            productSoldRecords.Add(CreateProductSold(38, 38, 321, now));   // Jelly Beans
            productSoldRecords.Add(CreateProductSold(39, 39, 543, now));   // M&M Peanut
            productSoldRecords.Add(CreateProductSold(40, 40, 234, now));   // Guylian Chocolate
            productSoldRecords.Add(CreateProductSold(41, 41, 156, now));   // Chocolat de Napoleon
            productSoldRecords.Add(CreateProductSold(42, 42, 678, now));   // Ferrero Rocher

            // ==================== FASHION SALES (IDs 43-54) ====================
            productSoldRecords.Add(CreateProductSold(43, 43, 267, now));   // Levis Backpack
            productSoldRecords.Add(CreateProductSold(44, 44, 345, now));   // SNSY Sandals
            productSoldRecords.Add(CreateProductSold(45, 45, 512, now));   // Levis Hoodie
            productSoldRecords.Add(CreateProductSold(46, 46, 198, now));   // Traum Hat
            productSoldRecords.Add(CreateProductSold(47, 47, 423, now));   // Traum Umbrella
            productSoldRecords.Add(CreateProductSold(48, 48, 289, now));   // Puma Backpack
            productSoldRecords.Add(CreateProductSold(49, 49, 734, now));   // Classic Black Sneakers
            productSoldRecords.Add(CreateProductSold(50, 50, 456, now));   // Crocs Pastel Unicorn
            productSoldRecords.Add(CreateProductSold(51, 51, 312, now));   // Puma Crossbody
            productSoldRecords.Add(CreateProductSold(52, 52, 189, now));   // Yumi Yellow Backpack
            productSoldRecords.Add(CreateProductSold(53, 53, 223, now));   // Guess Leather Bag
            productSoldRecords.Add(CreateProductSold(54, 54, 167, now));   // Parfois Flower Backpack

            // ==================== SERVICES SALES (IDs 55-57) ====================
            productSoldRecords.Add(CreateProductSold(55, 55, 1876, now));  // UPS Express Shipping
            productSoldRecords.Add(CreateProductSold(56, 56, 543, now));   // Gift Cards
            productSoldRecords.Add(CreateProductSold(57, 57, 234, now));   // Sustainable Packaging

            // Add all product sold records to context
            await context.ProductSolds.AddRangeAsync(productSoldRecords);
            await context.SaveChangesAsync();
        }

        private static ProductSold CreateProductSold(long id, long productId, int sold, DateTime now)
        {
            return new ProductSold
            {
                Id = id,
                ProductId = productId,
                Sold = sold,
                CreatedAt = now,
                UpdatedAt = now
            };
        }
    }
}
