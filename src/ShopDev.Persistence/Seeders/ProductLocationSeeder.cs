using ShopDev.Domain.Entities;

namespace ShopDev.Persistence.Seeders
{
    /// <summary>
    /// Seeds ProductLocation association data
    /// Maps products to their available locations/warehouses
    /// Strategy: Electronics & premium items in major hubs, Food in regional centers, Fashion everywhere
    /// Total: ~228 product-location relationships (57 products × ~4 locations each)
    /// </summary>
    public static class ProductLocationSeeder
    {
        public static async Task SeedProductLocationsAsync(AppDbContext context)
        {
            // Check if product locations already exist
            if (context.ProductLocations.Any())
                return;

            var now = DateTime.UtcNow;
            var productLocations = new List<ProductLocation>();

            // ==================== LOCATION DISTRIBUTION STRATEGY ====================
            // Electronics (1-24): Premium locations (1, 2, 6, 9, 10) - High-value inventory
            // Food (25-42): Regional distribution (1, 2, 3, 4, 5) - Perishable, need regional access
            // Fashion (43-54): All major locations (1, 2, 3, 4, 5, 6, 7, 8) - Broad distribution
            // Services (55-57): Main hubs (1, 2, 6) - Virtual/digital services

            // ==================== ELECTRONICS (Products 1-24) ====================
            // Premium electronics distributed to major hubs for better control

            // Product 1-6: Gaming & Console (All major locations)
            AddProductToLocations(productLocations, 1, new[] { 1L, 2L, 6L, 9L, 10L }, now);  // Oculus Quest 2
            AddProductToLocations(productLocations, 2, new[] { 1L, 2L, 6L, 9L, 10L }, now);  // Nintendo Switch
            AddProductToLocations(productLocations, 3, new[] { 1L, 2L, 3L, 6L, 10L }, now);  // Xiaomi WiFi
            AddProductToLocations(productLocations, 4, new[] { 1L, 2L, 6L, 9L, 10L }, now);  // AMD Ryzen
            AddProductToLocations(productLocations, 5, new[] { 1L, 2L, 6L, 9L, 10L }, now);  // Aorus GPU
            AddProductToLocations(productLocations, 6, new[] { 1L, 2L, 6L, 9L, 10L }, now);  // Xbox Series X

            // Product 7-12: Computing peripherals & keyboards
            AddProductToLocations(productLocations, 7, new[] { 1L, 2L, 3L, 6L, 10L }, now);  // Logi Keyboard
            AddProductToLocations(productLocations, 8, new[] { 1L, 2L, 6L, 9L, 10L }, now);  // ARTLINE Overlord PC
            AddProductToLocations(productLocations, 9, new[] { 1L, 2L, 6L, 9L, 10L }, now);  // ARTLINE Samurai PC
            AddProductToLocations(productLocations, 10, new[] { 1L, 2L, 6L, 9L, 10L }, now); // PlayStation 5
            AddProductToLocations(productLocations, 11, new[] { 1L, 2L, 3L, 6L, 10L }, now);  // SteamDeck
            AddProductToLocations(productLocations, 12, new[] { 1L, 2L, 3L, 6L, 10L }, now);  // A4 Naraka Keyboard

            // Product 13-18: Security, audio, phones
            AddProductToLocations(productLocations, 13, new[] { 1L, 2L, 3L, 6L }, now);      // Triple Camera
            AddProductToLocations(productLocations, 14, new[] { 1L, 2L, 6L, 9L, 10L }, now); // iPhone 13 Pro Max
            AddProductToLocations(productLocations, 15, new[] { 1L, 2L, 6L, 10L }, now);    // Reference Speakers
            AddProductToLocations(productLocations, 16, new[] { 1L, 2L, 3L, 6L, 10L }, now);  // ELITE Cooler
            AddProductToLocations(productLocations, 17, new[] { 1L, 2L, 3L, 5L, 6L }, now);   // Smart Watch
            AddProductToLocations(productLocations, 18, new[] { 1L, 2L, 6L, 9L, 10L }, now); // iPhone 12 Pro Max

            // Product 19-24: Premium phones, monitors, tablets, drones, laptops
            AddProductToLocations(productLocations, 19, new[] { 1L, 2L, 6L, 9L, 10L }, now); // iPhone 13 Pro Max Gold
            AddProductToLocations(productLocations, 20, new[] { 1L, 2L, 6L, 9L }, now);     // HTC VIVE Pro 2
            AddProductToLocations(productLocations, 21, new[] { 1L, 2L, 6L, 10L }, now);    // Samsung Odyssey G9
            AddProductToLocations(productLocations, 22, new[] { 1L, 2L, 3L, 6L, 10L }, now);  // HiPad Max
            AddProductToLocations(productLocations, 23, new[] { 1L, 2L, 6L, 9L, 10L }, now); // Quadcopter Drone
            AddProductToLocations(productLocations, 24, new[] { 1L, 2L, 6L, 10L }, now);    // Acer Laptop

            // ==================== FOOD & BEVERAGES (Products 25-42) ====================
            // Food distributed to regional centers for faster delivery of perishables

            // Product 25-30: Coffee, beverages
            AddProductToLocations(productLocations, 25, new[] { 1L, 2L, 3L, 4L, 5L }, now);  // Egoiste Coffee
            AddProductToLocations(productLocations, 26, new[] { 1L, 2L, 3L, 4L, 5L }, now);  // Coca Cola
            AddProductToLocations(productLocations, 27, new[] { 1L, 2L, 3L, 4L, 5L }, now);  // Spry Gum
            AddProductToLocations(productLocations, 28, new[] { 1L, 2L, 3L, 4L, 5L }, now);  // Monster Energy
            AddProductToLocations(productLocations, 29, new[] { 1L, 2L, 3L, 4L, 5L }, now);  // Evian Water
            AddProductToLocations(productLocations, 30, new[] { 1L, 2L, 3L, 4L, 5L }, now);  // Schweppes

            // Product 31-36: Coffee capsules, quinoa, oats, instant coffee, olive oil, jam
            AddProductToLocations(productLocations, 31, new[] { 1L, 2L, 3L, 4L, 5L }, now);  // Dolce Gusto
            AddProductToLocations(productLocations, 32, new[] { 1L, 2L, 3L, 4L, 5L }, now);  // BeGood Quinoa
            AddProductToLocations(productLocations, 33, new[] { 1L, 2L, 3L, 4L, 5L }, now);  // Nordic Oats
            AddProductToLocations(productLocations, 34, new[] { 1L, 2L, 3L, 4L, 5L }, now);  // Jacobs Coffee
            AddProductToLocations(productLocations, 35, new[] { 1L, 2L, 3L, 4L, 5L }, now);  // Goodwill Oil
            AddProductToLocations(productLocations, 36, new[] { 1L, 2L, 3L, 4L, 5L }, now);  // Pergale Jam

            // Product 37-42: Candy, chocolates
            AddProductToLocations(productLocations, 37, new[] { 1L, 2L, 3L, 4L, 5L }, now);  // Skittles
            AddProductToLocations(productLocations, 38, new[] { 1L, 2L, 3L, 4L, 5L }, now);  // Jelly Beans
            AddProductToLocations(productLocations, 39, new[] { 1L, 2L, 3L, 4L, 5L }, now);  // M&M Chocolate
            AddProductToLocations(productLocations, 40, new[] { 1L, 2L, 3L, 4L, 5L }, now);  // Guylian
            AddProductToLocations(productLocations, 41, new[] { 1L, 2L, 3L, 4L, 5L }, now);  // Chocolat Napoleon
            AddProductToLocations(productLocations, 42, new[] { 1L, 2L, 3L, 4L, 5L }, now);  // Ferrero Rocher

            // ==================== FASHION (Products 43-54) ====================
            // Fashion distributed broadly across all regions for better market penetration

            // Product 43-48: Backpacks, sandals, hoodies, hats, umbrellas
            AddProductToLocations(productLocations, 43, new[] { 1L, 2L, 3L, 4L, 5L, 6L, 7L, 8L }, now);  // Levis Backpack
            AddProductToLocations(productLocations, 44, new[] { 1L, 2L, 3L, 4L, 5L, 6L, 7L, 8L }, now);  // SNSY Sandals
            AddProductToLocations(productLocations, 45, new[] { 1L, 2L, 3L, 4L, 5L, 6L, 7L, 8L }, now);  // Levis Hoodie
            AddProductToLocations(productLocations, 46, new[] { 1L, 2L, 3L, 4L, 5L, 6L, 7L, 8L }, now);  // Traum Hat
            AddProductToLocations(productLocations, 47, new[] { 1L, 2L, 3L, 4L, 5L, 6L, 7L, 8L }, now);  // Traum Umbrella
            AddProductToLocations(productLocations, 48, new[] { 1L, 2L, 3L, 4L, 5L, 6L, 7L, 8L }, now);  // Puma Backpack

            // Product 49-54: Sneakers, clogs, bags
            AddProductToLocations(productLocations, 49, new[] { 1L, 2L, 3L, 4L, 5L, 6L, 7L, 8L }, now);  // Classic Sneakers
            AddProductToLocations(productLocations, 50, new[] { 1L, 2L, 3L, 4L, 5L, 6L, 7L, 8L }, now);  // Crocs Clogs
            AddProductToLocations(productLocations, 51, new[] { 1L, 2L, 3L, 4L, 5L, 6L, 7L, 8L }, now);  // Puma Crossbody
            AddProductToLocations(productLocations, 52, new[] { 1L, 2L, 3L, 4L, 5L, 6L, 7L, 8L }, now);  // Yumi Backpack
            AddProductToLocations(productLocations, 53, new[] { 1L, 2L, 3L, 4L, 5L, 6L, 7L, 8L }, now);  // Guess Bag
            AddProductToLocations(productLocations, 54, new[] { 1L, 2L, 3L, 4L, 5L, 6L, 7L, 8L }, now);  // Parfois Backpack

            // ==================== SERVICES (Products 55-57) ====================
            // Services available at main hubs (virtual/digital distribution)

            AddProductToLocations(productLocations, 55, new[] { 1L, 2L, 6L }, now);  // UPS Shipping
            AddProductToLocations(productLocations, 56, new[] { 1L, 2L, 6L }, now);  // Gift Cards
            AddProductToLocations(productLocations, 57, new[] { 1L, 2L, 6L }, now);  // Sustainable Packaging

            // Add all to context
            await context.ProductLocations.AddRangeAsync(productLocations);
            await context.SaveChangesAsync();
        }

        /// <summary>
        /// Helper method to add a product to multiple locations
        /// </summary>
        private static void AddProductToLocations(List<ProductLocation> productLocations, long productId, long[] locationIds, DateTime now)
        {
            foreach (var locationId in locationIds)
            {
                productLocations.Add(new ProductLocation
                {
                    ProductId = productId,
                    LocationId = locationId,
                    CreatedAt = now,
                    UpdatedAt = now
                });
            }
        }
    }
}
