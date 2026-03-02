using ShopDev.Domain.Entities;
using ShopDev.Persistence;

namespace ShopDev.Persistence.Seeders
{
    /// <summary>
    /// Seeds Brand data - Product brand information extracted from product attributes
    /// Total: 50 unique brands across all product categories
    /// </summary>
    public static class BrandSeeder
    {
        public static async Task SeedBrandsAsync(AppDbContext context)
        {
            // Check if brands already exist
            if (context.Brands.Any())
                return;

            var now = DateTime.UtcNow;
            var brands = new List<Brand>();

            // ==================== ELECTRONICS BRANDS ====================
            brands.Add(CreateBrand(1, "Meta", "Leading VR and virtual reality technology company", "https://example.com/logos/meta.png", now));
            brands.Add(CreateBrand(2, "Nintendo", "Japanese gaming company known for gaming consoles", "https://example.com/logos/nintendo.png", now));
            brands.Add(CreateBrand(3, "Xiaomi", "Chinese technology company specializing in consumer electronics", "https://example.com/logos/xiaomi.png", now));
            brands.Add(CreateBrand(4, "AMD", "Advanced Micro Devices - processor and GPU manufacturer", "https://example.com/logos/amd.png", now));
            brands.Add(CreateBrand(5, "Gigabyte Aorus", "Gaming graphics cards and computer hardware", "https://example.com/logos/gigabyte-aorus.png", now));
            brands.Add(CreateBrand(6, "Microsoft", "American technology multinational", "https://example.com/logos/microsoft.png", now));
            brands.Add(CreateBrand(7, "Logitech", "Computer peripherals and accessories manufacturer", "https://example.com/logos/logitech.png", now));
            brands.Add(CreateBrand(8, "ARTLINE", "Ukrainian gaming PC builder", "https://example.com/logos/artline.png", now));
            brands.Add(CreateBrand(9, "Sony", "Japanese electronics and entertainment conglomerate", "https://example.com/logos/sony.png", now));
            brands.Add(CreateBrand(10, "Valve", "American video game developer and publisher", "https://example.com/logos/valve.png", now));
            brands.Add(CreateBrand(11, "A4Tech", "Computer peripheral manufacturer", "https://example.com/logos/a4tech.png", now));
            brands.Add(CreateBrand(12, "Generic", "Generic or unbranded products", "https://example.com/logos/generic.png", now));
            brands.Add(CreateBrand(13, "Apple", "American technology company", "https://example.com/logos/apple.png", now));
            brands.Add(CreateBrand(14, "Klipsch", "Professional audio speaker manufacturer", "https://example.com/logos/klipsch.png", now));
            brands.Add(CreateBrand(15, "Cooler Master", "Computer cooling and case manufacturer", "https://example.com/logos/cooler-master.png", now));
            brands.Add(CreateBrand(16, "HTC", "Taiwanese electronics company", "https://example.com/logos/htc.png", now));
            brands.Add(CreateBrand(17, "Samsung", "South Korean multinational conglomerate", "https://example.com/logos/samsung.png", now));
            brands.Add(CreateBrand(18, "Chuwi", "Chinese tablet and laptop manufacturer", "https://example.com/logos/chuwi.png", now));
            brands.Add(CreateBrand(19, "DJI", "Chinese manufacturer of drones and camera technology", "https://example.com/logos/dji.png", now));
            brands.Add(CreateBrand(20, "Acer", "Taiwanese computer hardware manufacturer", "https://example.com/logos/acer.png", now));

            // ==================== FOOD & BEVERAGE BRANDS ====================
            brands.Add(CreateBrand(21, "Egoiste", "Premium coffee brand", "https://example.com/logos/egoiste.png", now));
            brands.Add(CreateBrand(22, "Coca-Cola", "Global beverage company", "https://example.com/logos/coca-cola.png", now));
            brands.Add(CreateBrand(23, "Spry", "Sugar-free gum and candy manufacturer", "https://example.com/logos/spry.png", now));
            brands.Add(CreateBrand(24, "Monster", "Energy drink company", "https://example.com/logos/monster.png", now));
            brands.Add(CreateBrand(25, "Evian", "Mineral water brand", "https://example.com/logos/evian.png", now));
            brands.Add(CreateBrand(26, "Schweppes", "Beverage and soft drink company", "https://example.com/logos/schweppes.png", now));
            brands.Add(CreateBrand(27, "Nescafe Dolce Gusto", "Coffee capsule and beverage system", "https://example.com/logos/nescafe-dolce-gusto.png", now));
            brands.Add(CreateBrand(28, "BeGood Foods", "Organic superfood provider", "https://example.com/logos/begood-foods.png", now));
            brands.Add(CreateBrand(29, "Nordic", "Scandinavian food products", "https://example.com/logos/nordic.png", now));
            brands.Add(CreateBrand(30, "Jacobs", "Coffee and beverage brand", "https://example.com/logos/jacobs.png", now));
            brands.Add(CreateBrand(31, "Goodwill Sanca", "Olive oil producer", "https://example.com/logos/goodwill-sanca.png", now));
            brands.Add(CreateBrand(32, "Pergale", "Jam and preserve manufacturer", "https://example.com/logos/pergale.png", now));
            brands.Add(CreateBrand(33, "Skittles", "Colorful fruit candy brand", "https://example.com/logos/skittles.png", now));
            brands.Add(CreateBrand(34, "Jelly Belly", "Gourmet jelly bean manufacturer", "https://example.com/logos/jelly-belly.png", now));
            brands.Add(CreateBrand(35, "M&M's", "Chocolate candy brand", "https://example.com/logos/mms.png", now));
            brands.Add(CreateBrand(36, "Guylian", "Belgian chocolate manufacturer", "https://example.com/logos/guylian.png", now));
            brands.Add(CreateBrand(37, "Chocolat de Napoleon", "Luxury chocolate truffle brand", "https://example.com/logos/chocolat-de-napoleon.png", now));
            brands.Add(CreateBrand(38, "Ferrero", "Italian chocolate company", "https://example.com/logos/ferrero.png", now));

            // ==================== FASHION BRANDS ====================
            brands.Add(CreateBrand(39, "Levi's", "Denim and casual wear brand", "https://example.com/logos/levis.png", now));
            brands.Add(CreateBrand(40, "SNSY", "Vietnamese footwear brand", "https://example.com/logos/snsy.png", now));
            brands.Add(CreateBrand(41, "Traum", "Fashion accessories brand", "https://example.com/logos/traum.png", now));
            brands.Add(CreateBrand(42, "Puma", "Sports and lifestyle brand", "https://example.com/logos/puma.png", now));
            brands.Add(CreateBrand(43, "Crocs", "Casual footwear brand", "https://example.com/logos/crocs.png", now));
            brands.Add(CreateBrand(44, "Yumi", "Fashion bags and accessories", "https://example.com/logos/yumi.png", now));
            brands.Add(CreateBrand(45, "Guess", "American fashion brand", "https://example.com/logos/guess.png", now));
            brands.Add(CreateBrand(46, "Parfois", "Portuguese fashion accessories brand", "https://example.com/logos/parfois.png", now));

            // ==================== SERVICE BRANDS ====================
            brands.Add(CreateBrand(47, "UPS", "United Parcel Service - logistics and shipping", "https://example.com/logos/ups.png", now));
            brands.Add(CreateBrand(48, "ShopDev", "Platform's own brand for gift cards and loyalty", "https://example.com/logos/shopdev.png", now));
            brands.Add(CreateBrand(49, "ShopDev Green", "Sustainability and eco-friendly services", "https://example.com/logos/shopdev-green.png", now));

            // Add all brands to context
            await context.Brands.AddRangeAsync(brands);
            await context.SaveChangesAsync();
        }

        private static Brand CreateBrand(long id, string name, string description, string logoUrl, DateTime now)
        {
            return new Brand
            {
                Id = id,
                Name = name,
                Description = description,
                LogoUrl = logoUrl,
                CreatedAt = now,
                UpdatedAt = now
            };
        }
    }
}
