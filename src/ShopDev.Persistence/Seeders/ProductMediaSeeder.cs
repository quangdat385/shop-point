using ShopDev.Domain.Entities;

namespace ShopDev.Persistence.Seeders
{
    /// <summary>
    /// Seeds ProductMedia data
    /// Maps products to their image/video media files
    /// Total: 57 products with media (1 primary image each)
    /// </summary>
    public static class ProductMediaSeeder
    {
        public static async Task SeedProductMediaAsync(AppDbContext context)
        {
            // Check if product media already exists
            if (context.ProductMedias.Any())
                return;

            var now = DateTime.UtcNow;
            var productMedias = new List<ProductMedia>();

            // ==================== ELECTRONICS MEDIA (Product IDs 1-24) ====================

            // Product 1: Oculus Quest 2 VR Headset
            productMedias.Add(CreateProductMedia(1, "image", "uploads/products/electronics/1.webp", "uploads/products/electronics/1-thumb.webp", now));

            // Product 2: Nintendo Switch Gaming Console
            productMedias.Add(CreateProductMedia(2, "image", "uploads/products/electronics/2.webp", "uploads/products/electronics/2-thumb.webp", now));

            // Product 3: Xiaomi WiFI Repeater Pro
            productMedias.Add(CreateProductMedia(3, "image", "uploads/products/electronics/3.webp", "uploads/products/electronics/3-thumb.webp", now));

            // Product 4: AMD Ryzen 7 5700X Processor
            productMedias.Add(CreateProductMedia(4, "image", "uploads/products/electronics/4.webp", "uploads/products/electronics/4-thumb.webp", now));

            // Product 5: Aorus Radeon RX 6750 XT GPU
            productMedias.Add(CreateProductMedia(5, "image", "uploads/products/electronics/5.webp", "uploads/products/electronics/5-thumb.webp", now));

            // Product 6: Xbox Series X Gaming Console
            productMedias.Add(CreateProductMedia(6, "image", "uploads/products/electronics/6.webp", "uploads/products/electronics/6-thumb.webp", now));

            // Product 7: Logi Wireless Keyboard
            productMedias.Add(CreateProductMedia(7, "image", "uploads/products/electronics/7.webp", "uploads/products/electronics/7-thumb.webp", now));

            // Product 8: ARTLINE Overlord Gaming PC
            productMedias.Add(CreateProductMedia(8, "image", "uploads/products/electronics/8.webp", "uploads/products/electronics/8-thumb.webp", now));

            // Product 9: ARTLINE Samurai Gaming PC
            productMedias.Add(CreateProductMedia(9, "image", "uploads/products/electronics/9.webp", "uploads/products/electronics/9-thumb.webp", now));

            // Product 10: PlayStation 5 Gaming Console
            productMedias.Add(CreateProductMedia(10, "image", "uploads/products/electronics/10.webp", "uploads/products/electronics/10-thumb.webp", now));

            // Product 11: SteamDeck Gaming Console
            productMedias.Add(CreateProductMedia(11, "image", "uploads/products/electronics/11.webp", "uploads/products/electronics/11-thumb.webp", now));

            // Product 12: A4 Naraka Gaming Pro Keyboard
            productMedias.Add(CreateProductMedia(12, "image", "uploads/products/electronics/12.webp", "uploads/products/electronics/12-thumb.webp", now));

            // Product 13: Triple Camera Security System
            productMedias.Add(CreateProductMedia(13, "image", "uploads/products/electronics/13.webp", "uploads/products/electronics/13-thumb.webp", now));

            // Product 14: iPhone 13 Pro Max
            productMedias.Add(CreateProductMedia(14, "image", "uploads/products/electronics/14.webp", "uploads/products/electronics/14-thumb.webp", now));

            // Product 15: Reference Premiere Monitor Speakers
            productMedias.Add(CreateProductMedia(15, "image", "uploads/products/electronics/15.webp", "uploads/products/electronics/15-thumb.webp", now));

            // Product 16: ELITE LCD Liquid CPU Cooler
            productMedias.Add(CreateProductMedia(16, "image", "uploads/products/electronics/16.webp", "uploads/products/electronics/16-thumb.webp", now));

            // Product 17: Smart Watches Sport Edition
            productMedias.Add(CreateProductMedia(17, "image", "uploads/products/electronics/17.webp", "uploads/products/electronics/17-thumb.webp", now));

            // Product 18: iPhone 12 Pro Max
            productMedias.Add(CreateProductMedia(18, "image", "uploads/products/electronics/18.webp", "uploads/products/electronics/18-thumb.webp", now));

            // Product 19: iPhone 13 Pro Max Gold
            productMedias.Add(CreateProductMedia(19, "image", "uploads/products/electronics/19.webp", "uploads/products/electronics/19-thumb.webp", now));

            // Product 20: HTC VIVE Pro 2 VR Headset
            productMedias.Add(CreateProductMedia(20, "image", "uploads/products/electronics/20.webp", "uploads/products/electronics/20-thumb.webp", now));

            // Product 21: Samsung Odyssey G9 Gaming Monitor
            productMedias.Add(CreateProductMedia(21, "image", "uploads/products/electronics/21.webp", "uploads/products/electronics/21-thumb.webp", now));

            // Product 22: HiPad Max Tablet
            productMedias.Add(CreateProductMedia(22, "image", "uploads/products/electronics/22.webp", "uploads/products/electronics/22-thumb.webp", now));

            // Product 23: Quadcopter UAV Drone
            productMedias.Add(CreateProductMedia(23, "image", "uploads/products/electronics/23.webp", "uploads/products/electronics/23-thumb.webp", now));

            // Product 24: Acer GVB708 Laptop
            productMedias.Add(CreateProductMedia(24, "image", "uploads/products/electronics/24.webp", "uploads/products/electronics/24-thumb.webp", now));

            // ==================== FOOD & BEVERAGES MEDIA (Product IDs 25-42) ====================

            // Product 25: Egoiste Arabica Coffee Beans
            productMedias.Add(CreateProductMedia(25, "image", "uploads/products/food/1.webp", "uploads/products/food/1-thumb.webp", now));

            // Product 26: Coca Cola 330ml Can
            productMedias.Add(CreateProductMedia(26, "image", "uploads/products/food/2.webp", "uploads/products/food/2-thumb.webp", now));

            // Product 27: Spry Chewing Gum
            productMedias.Add(CreateProductMedia(27, "image", "uploads/products/food/3.webp", "uploads/products/food/3-thumb.webp", now));

            // Product 28: Monster Energy Drink
            productMedias.Add(CreateProductMedia(28, "image", "uploads/products/food/4.webp", "uploads/products/food/4-thumb.webp", now));

            // Product 29: Evian Mineral Water
            productMedias.Add(CreateProductMedia(29, "image", "uploads/products/food/5.webp", "uploads/products/food/5-thumb.webp", now));

            // Product 30: Schweppes Lemon Drink
            productMedias.Add(CreateProductMedia(30, "image", "uploads/products/food/6.webp", "uploads/products/food/6-thumb.webp", now));

            // Product 31: Dolce Gusto Cappuccino
            productMedias.Add(CreateProductMedia(31, "image", "uploads/products/food/7.webp", "uploads/products/food/7-thumb.webp", now));

            // Product 32: BeGood Foods Black Quinoa
            productMedias.Add(CreateProductMedia(32, "image", "uploads/products/food/8.webp", "uploads/products/food/8-thumb.webp", now));

            // Product 33: Nordic Oats Gluten Free
            productMedias.Add(CreateProductMedia(33, "image", "uploads/products/food/9.webp", "uploads/products/food/9-thumb.webp", now));

            // Product 34: Jacobs Milka Instant Coffee
            productMedias.Add(CreateProductMedia(34, "image", "uploads/products/food/10.webp", "uploads/products/food/10-thumb.webp", now));

            // Product 35: Goodwill Sanca Olive Oil
            productMedias.Add(CreateProductMedia(35, "image", "uploads/products/food/11.webp", "uploads/products/food/11-thumb.webp", now));

            // Product 36: Pergale Picks Strawberry Jam
            productMedias.Add(CreateProductMedia(36, "image", "uploads/products/food/12.webp", "uploads/products/food/12-thumb.webp", now));

            // Product 37: Skittles Fruitty Candy
            productMedias.Add(CreateProductMedia(37, "image", "uploads/products/food/13.webp", "uploads/products/food/13-thumb.webp", now));

            // Product 38: Jelly Bean Assortment
            productMedias.Add(CreateProductMedia(38, "image", "uploads/products/food/14.webp", "uploads/products/food/14-thumb.webp", now));

            // Product 39: M&M Peanut Chocolate
            productMedias.Add(CreateProductMedia(39, "image", "uploads/products/food/15.webp", "uploads/products/food/15-thumb.webp", now));

            // Product 40: Guylian Seashells Belgian Chocolate
            productMedias.Add(CreateProductMedia(40, "image", "uploads/products/food/16.webp", "uploads/products/food/16-thumb.webp", now));

            // Product 41: Chocolat de Napoleon Truffles
            productMedias.Add(CreateProductMedia(41, "image", "uploads/products/food/17.webp", "uploads/products/food/17-thumb.webp", now));

            // Product 42: Ferrero Rocher Chocolate
            productMedias.Add(CreateProductMedia(42, "image", "uploads/products/food/18.webp", "uploads/products/food/18-thumb.webp", now));

            // ==================== FASHION MEDIA (Product IDs 43-54) ====================

            // Product 43: Levis Issue Backpack
            productMedias.Add(CreateProductMedia(43, "image", "uploads/products/fashion/1.webp", "uploads/products/fashion/1-thumb.webp", now));

            // Product 44: SNSY Fancy Woman Sandals
            productMedias.Add(CreateProductMedia(44, "image", "uploads/products/fashion/2.webp", "uploads/products/fashion/2-thumb.webp", now));

            // Product 45: Levis Classic Red Hoodie
            productMedias.Add(CreateProductMedia(45, "image", "uploads/products/fashion/3.webp", "uploads/products/fashion/3-thumb.webp", now));

            // Product 46: Traum Signature Graffiti Hat
            productMedias.Add(CreateProductMedia(46, "image", "uploads/products/fashion/4.webp", "uploads/products/fashion/4-thumb.webp", now));

            // Product 47: Traum Yellow Umbrella
            productMedias.Add(CreateProductMedia(47, "image", "uploads/products/fashion/5.webp", "uploads/products/fashion/5-thumb.webp", now));

            // Product 48: Puma Ocean Colors Backpack
            productMedias.Add(CreateProductMedia(48, "image", "uploads/products/fashion/6.webp", "uploads/products/fashion/6-thumb.webp", now));

            // Product 49: Classic Black Sneakers
            productMedias.Add(CreateProductMedia(49, "image", "uploads/products/fashion/7.webp", "uploads/products/fashion/7-thumb.webp", now));

            // Product 50: Crocs Unicorn Dreams
            productMedias.Add(CreateProductMedia(50, "image", "uploads/products/fashion/8.webp", "uploads/products/fashion/8-thumb.webp", now));

            // Product 51: Puma Crossbody Bag
            productMedias.Add(CreateProductMedia(51, "image", "uploads/products/fashion/9.webp", "uploads/products/fashion/9-thumb.webp", now));

            // Product 52: Yumi Sunny Yellow Backpack
            productMedias.Add(CreateProductMedia(52, "image", "uploads/products/fashion/10.webp", "uploads/products/fashion/10-thumb.webp", now));

            // Product 53: Guess Black Leather Bag
            productMedias.Add(CreateProductMedia(53, "image", "uploads/products/fashion/11.webp", "uploads/products/fashion/11-thumb.webp", now));

            // Product 54: Parfois Woman Flower Backpack
            productMedias.Add(CreateProductMedia(54, "image", "uploads/products/fashion/12.webp", "uploads/products/fashion/12-thumb.webp", now));

            // ==================== SERVICES MEDIA (Product IDs 55-57) ====================

            // Product 55: UPS Express Shipping
            productMedias.Add(CreateProductMedia(55, "image", "uploads/products/services/1.webp", "uploads/products/services/1-thumb.webp", now));

            // Product 56: Gift Cards Loyalty Program
            productMedias.Add(CreateProductMedia(56, "image", "uploads/products/services/2.webp", "uploads/products/services/2-thumb.webp", now));

            // Product 57: Sustainable Packaging Service
            productMedias.Add(CreateProductMedia(57, "image", "uploads/products/services/3.webp", "uploads/products/services/3-thumb.webp", now));

            // Add all to context
            await context.ProductMedias.AddRangeAsync(productMedias);
            await context.SaveChangesAsync();
        }

        private static ProductMedia CreateProductMedia(long productId, string mediaType, string url, string? thumbnailUrl, DateTime now)
        {
            return new ProductMedia
            {
                ProductId = productId,
                MediaType = mediaType,
                Url = url,
                ThumbnailUrl = thumbnailUrl,
                CreatedAt = now,
                UpdatedAt = now
            };
        }
    }
}
