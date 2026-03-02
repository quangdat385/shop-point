using ShopDev.Domain.Entities;
using System.Text.Json;

namespace ShopDev.Persistence.Seeders
{
    /// <summary>
    /// Seeds SdProduct data - Basic product information with general attributes
    /// Detail SKU attributes are handled by SkuSeeder
    /// Total: 57 unique products (Electronics: 1-24, Food: 25-42, Fashion: 43-54, Services: 55-57)
    /// </summary>
    public static class SdProductSeeder
    {
        public static async Task SeedSdProductsAsync(AppDbContext context)
        {
            // Check if products already exist
            if (context.SdProducts.Any())
                return;
            // Ensure at least one shop exists
            var defaultShop = context.Shops.FirstOrDefault();
            if (defaultShop == null)
            {
                defaultShop = new Shop
                {
                    Id = 1,
                    ShopName = "Đạt Nguyễn",
                    OwnerId = 1
                };
                context.Shops.Add(defaultShop);
                await context.SaveChangesAsync();
            }

            var now = DateTime.UtcNow;
            var products = new List<SdProduct>();
            long productId = 1;

            // ==================== ELECTRONICS PRODUCTS (IDs 1-24) ====================
            products.Add(CreateProduct(productId++, "SPU-ELEC-001", "Oculus Quest 2 VR Headset",
                "Premium VR headset with advanced features", "electronics", "piece", 1, defaultShop.Id, 1, now,
                new
                {
                    brand = "Meta",
                    warranty = "1 year",
                    connectivity = new[] { "WiFi", "Bluetooth", "USB-C" },
                    country_of_origin = "CN"
                }));

            products.Add(CreateProduct(productId++, "SPU-ELEC-002", "Nintendo Switch Gaming Console",
                "Hybrid gaming console for portable and docked play", "electronics", "piece", 2, defaultShop.Id, 2, now,
                new
                {
                    brand = "Nintendo",
                    warranty = "1 year",
                    connectivity = new[] { "WiFi", "Bluetooth", "HDMI" },
                    country_of_origin = "JP"
                }));

            products.Add(CreateProduct(productId++, "SPU-ELEC-003", "Xiaomi WiFI Repeater Pro",
                "High-speed WiFi range extender", "electronics", "piece", 3, defaultShop.Id, 3, now,
                new
                {
                    brand = "Xiaomi",
                    warranty = "1 year",
                    connectivity = new[] { "WiFi 802.11ac", "Ethernet" },
                    country_of_origin = "CN"
                }));

            products.Add(CreateProduct(productId++, "SPU-ELEC-004", "AMD Ryzen 7 5700X Processor",
                "8-core high-performance processor", "electronics", "piece", 4, defaultShop.Id, 4, now,
                new
                {
                    brand = "AMD",
                    warranty = "3 years",
                    socket = "AM4",
                    country_of_origin = "TW"
                }));

            products.Add(CreateProduct(productId++, "SPU-ELEC-005", "Aorus Radeon RX 6750 XT GPU",
                "Advanced graphics card for gaming", "electronics", "piece", 5, defaultShop.Id, 5, now,
                new
                {
                    brand = "Gigabyte Aorus",
                    warranty = "3 years",
                    interface_type = "PCIe 4.0",
                    country_of_origin = "TW"
                }));

            products.Add(CreateProduct(productId++, "SPU-ELEC-006", "Xbox Series X Gaming Console",
                "Next-generation gaming console with 4K support", "electronics", "piece", 6, defaultShop.Id, 6, now,
                new
                {
                    brand = "Microsoft",
                    warranty = "1 year",
                    connectivity = new[] { "WiFi 6", "Ethernet", "HDMI 2.1", "USB 3.0" },
                    country_of_origin = "CN"
                }));

            products.Add(CreateProduct(productId++, "SPU-ELEC-007", "Logi Wireless Keyboard",
                "Ergonomic wireless keyboard", "electronics", "piece", 7, defaultShop.Id, 7, now,
                new
                {
                    brand = "Logitech",
                    warranty = "2 years",
                    connectivity = new[] { "2.4GHz Wireless", "Bluetooth" },
                    country_of_origin = "CN"
                }));

            products.Add(CreateProduct(productId++, "SPU-ELEC-008", "ARTLINE Overlord Gaming PC",
                "High-performance gaming PC with RTX graphics", "electronics", "piece", 8, defaultShop.Id, 8, now,
                new
                {
                    brand = "ARTLINE",
                    warranty = "2 years",
                    components = new[] { "RTX 3080", "i7-11700K", "32GB RAM", "1TB NVMe" },
                    country_of_origin = "UA"
                }));

            products.Add(CreateProduct(productId++, "SPU-ELEC-009", "ARTLINE Samurai Gaming PC",
                "Premium gaming PC with top-tier components", "electronics", "piece", 9, defaultShop.Id, 8, now,
                new
                {
                    brand = "ARTLINE",
                    warranty = "2 years",
                    components = new[] { "RTX 3090", "i9-11900K", "64GB RAM", "2TB NVMe" },
                    country_of_origin = "UA"
                }));

            products.Add(CreateProduct(productId++, "SPU-ELEC-010", "PlayStation 5 Gaming Console",
                "Latest generation PlayStation with SSD", "electronics", "piece", 10, defaultShop.Id, 9, now,
                new
                {
                    brand = "Sony",
                    warranty = "1 year",
                    connectivity = new[] { "WiFi 6", "Bluetooth 5.1", "HDMI 2.1", "USB-C" },
                    country_of_origin = "JP"
                }));

            products.Add(CreateProduct(productId++, "SPU-ELEC-011", "SteamDeck Gaming Console",
                "Portable gaming device with Linux-based OS", "electronics", "piece", 11, defaultShop.Id, 10, now,
                new
                {
                    brand = "Valve",
                    warranty = "1 year",
                    connectivity = new[] { "WiFi", "Bluetooth", "USB-C" },
                    country_of_origin = "CN"
                }));

            products.Add(CreateProduct(productId++, "SPU-ELEC-012", "A4 Naraka Gaming Pro Keyboard",
                "RGB mechanical gaming keyboard", "electronics", "piece", 12, defaultShop.Id, 11, now,
                new
                {
                    brand = "A4Tech",
                    warranty = "2 years",
                    features = new[] { "RGB Lighting", "Cherry MX Switches", "Programmable Keys" },
                    country_of_origin = "CN"
                }));

            products.Add(CreateProduct(productId++, "SPU-ELEC-013", "Triple Camera Security System",
                "Security camera system with night vision", "electronics", "piece", 13, defaultShop.Id, 12, now,
                new
                {
                    brand = "Generic",
                    warranty = "1 year",
                    features = new[] { "Night Vision", "Motion Detection", "Cloud Storage" },
                    country_of_origin = "CN"
                }));

            products.Add(CreateProduct(productId++, "SPU-ELEC-014", "iPhone 13 Pro Max",
                "Premium smartphone with advanced camera", "electronics", "piece", 14, defaultShop.Id, 13, now,
                new
                {
                    brand = "Apple",
                    warranty = "1 year",
                    connectivity = new[] { "5G", "WiFi 6", "Bluetooth 5.0", "Lightning" },
                    country_of_origin = "CN"
                }));

            products.Add(CreateProduct(productId++, "SPU-ELEC-015", "Reference Premiere Monitor Speakers",
                "Professional audio speakers for studio", "electronics", "piece", 15, defaultShop.Id, 14, now,
                new
                {
                    brand = "Klipsch",
                    warranty = "2 years",
                    connectivity = new[] { "XLR", "TRS", "RCA" },
                    country_of_origin = "US"
                }));

            products.Add(CreateProduct(productId++, "SPU-ELEC-016", "ELITE LCD Liquid CPU Cooler",
                "Advanced liquid cooling solution", "electronics", "piece", 16, defaultShop.Id, 15, now,
                new
                {
                    brand = "Cooler Master",
                    warranty = "5 years",
                    compatibility = new[] { "Intel LGA1700", "AMD AM4", "AMD AM5" },
                    country_of_origin = "TW"
                }));

            products.Add(CreateProduct(productId++, "SPU-ELEC-017", "Smart Watches Sport Edition",
                "Wearable smartwatch with fitness tracking", "electronics", "piece", 17, defaultShop.Id, 12, now,
                new
                {
                    brand = "Generic",
                    warranty = "1 year",
                    features = new[] { "Heart Rate", "GPS", "Water Resistant", "Sleep Tracking" },
                    country_of_origin = "CN"
                }));

            products.Add(CreateProduct(productId++, "SPU-ELEC-018", "iPhone 12 Pro Max",
                "Previous generation premium smartphone", "electronics", "piece", 18, defaultShop.Id, 13, now,
                new
                {
                    brand = "Apple",
                    warranty = "1 year",
                    connectivity = new[] { "5G", "WiFi 6", "Bluetooth 5.0", "Lightning" },
                    country_of_origin = "CN"
                }));

            products.Add(CreateProduct(productId++, "SPU-ELEC-019", "iPhone 13 Pro Max Gold",
                "Premium smartphone in gold variant", "electronics", "piece", 19, defaultShop.Id, 13, now,
                new
                {
                    brand = "Apple",
                    warranty = "1 year",
                    connectivity = new[] { "5G", "WiFi 6", "Bluetooth 5.0", "Lightning" },
                    country_of_origin = "CN"
                }));

            products.Add(CreateProduct(productId++, "SPU-ELEC-020", "HTC VIVE Pro 2 VR Headset",
                "Professional VR headset", "electronics", "piece", 20, defaultShop.Id, 16, now,
                new
                {
                    brand = "HTC",
                    warranty = "1 year",
                    features = new[] { "5K Resolution", "120Hz", "SteamVR Tracking" },
                    country_of_origin = "TW"
                }));

            products.Add(CreateProduct(productId++, "SPU-ELEC-021", "Samsung Odyssey G9 Gaming Monitor",
                "Ultra-wide curved gaming monitor", "electronics", "piece", 21, defaultShop.Id, 17, now,
                new
                {
                    brand = "Samsung",
                    warranty = "3 years",
                    features = new[] { "49-inch", "240Hz", "1ms Response", "G-Sync Compatible" },
                    country_of_origin = "KR"
                }));

            products.Add(CreateProduct(productId++, "SPU-ELEC-022", "HiPad Max Tablet",
                "Large screen tablet with Snapdragon", "electronics", "piece", 22, defaultShop.Id, 18, now,
                new
                {
                    brand = "Chuwi",
                    warranty = "1 year",
                    connectivity = new[] { "WiFi", "Bluetooth", "USB-C" },
                    country_of_origin = "CN"
                }));

            products.Add(CreateProduct(productId++, "SPU-ELEC-023", "Quadcopter UAV Drone",
                "Drone with 4K video recording", "electronics", "piece", 23, defaultShop.Id, 19, now,
                new
                {
                    brand = "DJI",
                    warranty = "1 year",
                    features = new[] { "4K Camera", "GPS", "Obstacle Avoidance", "30min Flight" },
                    default_images = new[] { "p/elec/drone/quadcopter-4k.jpg" },
                    country_of_origin = "CN"
                }));

            products.Add(CreateProduct(productId++, "SPU-ELEC-024", "Acer GVB708 Laptop",
                "Portable laptop with 15-inch display", "electronics", "piece", 24, defaultShop.Id, 20, now,
                new
                {
                    brand = "Acer",
                    warranty = "2 years",
                    connectivity = new[] { "WiFi 6", "Bluetooth", "USB-C", "HDMI" },
                    country_of_origin = "TW"
                }));

            // ==================== FOOD & BEVERAGES (IDs 25-42) ====================
            products.Add(CreateProduct(productId++, "SPU-FOOD-001", "Egoiste Arabica Coffee Beans",
                "Premium arabica coffee beans", "food", "kg", 25, defaultShop.Id, 21, now,
                new
                {
                    brand = "Egoiste",
                    origin = "Brazil",
                    roast_level = "Medium",
                    certifications = new[] { "Organic", "Fair Trade" },
                    country_of_origin = "BR"
                }));

            products.Add(CreateProduct(productId++, "SPU-FOOD-002", "Coca Cola 330ml Can",
                "Classic cola beverage", "food", "pack", 26, defaultShop.Id, 22, now,
                new
                {
                    brand = "Coca-Cola",
                    pack_sizes = new[] { "6-pack", "12-pack", "24-pack" },
                    storage = "Cool and dry place",
                    country_of_origin = "US"
                }));

            products.Add(CreateProduct(productId++, "SPU-FOOD-003", "Spry Chewing Gum",
                "Sugar-free chewing gum", "food", "pack", 27, defaultShop.Id, 23, now,
                new
                {
                    brand = "Spry",
                    flavors = new[] { "Mint", "Spearmint", "Cinnamon" },
                    sugar_free = true,
                    country_of_origin = "US"
                }));

            products.Add(CreateProduct(productId++, "SPU-FOOD-004", "Monster Energy Drink",
                "Energy drink with high caffeine", "food", "pack", 28, defaultShop.Id, 24, now,
                new
                {
                    brand = "Monster",
                    flavors = new[] { "Original", "Ultra", "The Doctor" },
                    caffeine_content = "160mg per can",
                    country_of_origin = "US"
                }));

            products.Add(CreateProduct(productId++, "SPU-FOOD-005", "Evian Mineral Water",
                "Pure mineral water from French Alps", "food", "pack", 29, defaultShop.Id, 25, now,
                new
                {
                    brand = "Evian",
                    source = "French Alps",
                    pack_sizes = new[] { "500ml", "1L", "1.5L" },
                    country_of_origin = "FR"
                }));

            products.Add(CreateProduct(productId++, "SPU-FOOD-006", "Schweppes Lemon Drink",
                "Lemon-flavored soft drink", "food", "pack", 30, defaultShop.Id, 26, now,
                new
                {
                    brand = "Schweppes",
                    flavors = new[] { "Lemon", "Tonic", "Ginger Ale" },
                    country_of_origin = "UK"
                }));

            products.Add(CreateProduct(productId++, "SPU-FOOD-007", "Dolce Gusto Cappuccino",
                "Coffee capsules for Dolce Gusto", "food", "pack", 31, defaultShop.Id, 27, now,
                new
                {
                    brand = "Nescafe Dolce Gusto",
                    compatibility = "Dolce Gusto machines",
                    flavors = new[] { "Cappuccino", "Latte", "Espresso" },
                    country_of_origin = "DE"
                }));

            products.Add(CreateProduct(productId++, "SPU-FOOD-008", "BeGood Foods Black Quinoa",
                "Organic black quinoa superfood", "food", "g", 32, defaultShop.Id, 28, now,
                new
                {
                    brand = "BeGood Foods",
                    certifications = new[] { "Organic", "Gluten-Free", "Non-GMO" },
                    origin = "Peru",
                    country_of_origin = "PE"
                }));

            products.Add(CreateProduct(productId++, "SPU-FOOD-009", "Nordic Oats Gluten Free",
                "Gluten-free oats", "food", "kg", 33, defaultShop.Id, 29, now,
                new
                {
                    brand = "Nordic",
                    certifications = new[] { "Gluten-Free", "Organic" },
                    country_of_origin = "FI"
                }));

            products.Add(CreateProduct(productId++, "SPU-FOOD-010", "Jacobs Milka Instant Coffee",
                "Instant coffee with chocolate flavor", "food", "g", 34, defaultShop.Id, 30, now,
                new
                {
                    brand = "Jacobs",
                    flavor = "Chocolate",
                    country_of_origin = "DE"
                }));

            products.Add(CreateProduct(productId++, "SPU-FOOD-011", "Goodwill Sanca Olive Oil",
                "Extra virgin olive oil from Spain", "food", "L", 35, defaultShop.Id, 31, now,
                new
                {
                    brand = "Goodwill Sanca",
                    type = "Extra Virgin",
                    origin = "Spain",
                    country_of_origin = "ES"
                }));

            products.Add(CreateProduct(productId++, "SPU-FOOD-012", "Pergale Picks Strawberry Jam",
                "Fresh strawberry preserves", "food", "kg", 36, defaultShop.Id, 32, now,
                new
                {
                    brand = "Pergale",
                    flavors = new[] { "Strawberry", "Raspberry", "Blueberry" },
                    country_of_origin = "LT"
                }));

            products.Add(CreateProduct(productId++, "SPU-FOOD-013", "Skittles Fruitty Candy",
                "Colorful fruit-flavored candy", "food", "pack", 37, defaultShop.Id, 33, now,
                new
                {
                    brand = "Skittles",
                    flavors = new[] { "Original", "Tropical", "Wild Berry" },
                    country_of_origin = "US"
                }));

            products.Add(CreateProduct(productId++, "SPU-FOOD-014", "Jelly Bean Assortment",
                "Gourmet jelly bean mix", "food", "cup", 38, defaultShop.Id, 34, now,
                new
                {
                    brand = "Jelly Belly",
                    flavors = new[] { "Assorted", "Sour", "Tropical" },
                    country_of_origin = "US"
                }));

            products.Add(CreateProduct(productId++, "SPU-FOOD-015", "M&M Peanut Chocolate",
                "Peanut-filled chocolate candies", "food", "kg", 39, defaultShop.Id, 35, now,
                new
                {
                    brand = "M&M's",
                    variants = new[] { "Peanut", "Plain", "Crispy" },
                    country_of_origin = "US"
                }));

            products.Add(CreateProduct(productId++, "SPU-FOOD-016", "Guylian Seashells Belgian Chocolate",
                "Premium Belgian chocolate seashells", "food", "box", 40, defaultShop.Id, 36, now,
                new
                {
                    brand = "Guylian",
                    type = "Belgian Praline",
                    gift_ready = true,
                    country_of_origin = "BE"
                }));

            products.Add(CreateProduct(productId++, "SPU-FOOD-017", "Chocolat de Napoleon Truffles",
                "Luxury chocolate truffles", "food", "box", 41, defaultShop.Id, 37, now,
                new
                {
                    brand = "Chocolat de Napoleon",
                    type = "Truffles",
                    gift_ready = true,
                    country_of_origin = "BE"
                }));

            products.Add(CreateProduct(productId++, "SPU-FOOD-018", "Ferrero Rocher Chocolate",
                "Classic golden hazelnut chocolates", "food", "pack", 42, defaultShop.Id, 38, now,
                new
                {
                    brand = "Ferrero",
                    pack_sizes = new[] { "3-pack", "16-pack", "24-pack" },
                    gift_ready = true,
                    country_of_origin = "IT"
                }));

            // ==================== FASHION (IDs 43-54) ====================
            products.Add(CreateProduct(productId++, "SPU-FASH-001", "Levis Issue Backpack",
                "Durable canvas backpack", "fashion", "piece", 43, defaultShop.Id, 39, now,
                new
                {
                    brand = "Levi's",
                    gender = "unisex",
                    material = "Canvas",
                    colors_available = new[] { "Black", "Navy", "Khaki" },
                    country_of_origin = "CN"
                }));

            products.Add(CreateProduct(productId++, "SPU-FASH-002", "SNSY Fancy Woman Sandals",
                "Comfortable women's sandals", "fashion", "piece", 44, defaultShop.Id, 40, now,
                new
                {
                    brand = "SNSY",
                    gender = "women",
                    material = "Leather",
                    sizes_available = new[] { "36", "37", "38", "39", "40" },
                    country_of_origin = "VN"
                }));

            products.Add(CreateProduct(productId++, "SPU-FASH-003", "Levis Classic Red Hoodie",
                "Classic red hoodie with iconic branding", "fashion", "piece", 45, defaultShop.Id, 39, now,
                new
                {
                    brand = "Levi's",
                    gender = "unisex",
                    material = "100% Cotton",
                    sizes_available = new[] { "S", "M", "L", "XL", "XXL" },
                    care = "Machine wash cold",
                    country_of_origin = "BD"
                }));

            products.Add(CreateProduct(productId++, "SPU-FASH-004", "Traum Signature Graffiti Hat",
                "Trendy graffiti-style baseball cap", "fashion", "piece", 46, defaultShop.Id, 41, now,
                new
                {
                    brand = "Traum",
                    gender = "unisex",
                    material = "Cotton",
                    adjustable = true,
                    country_of_origin = "CN"
                }));

            products.Add(CreateProduct(productId++, "SPU-FASH-005", "Traum Yellow Umbrella",
                "Bright yellow compact umbrella", "fashion", "piece", 47, defaultShop.Id, 41, now,
                new
                {
                    brand = "Traum",
                    gender = "unisex",
                    colors_available = new[] { "Yellow", "Blue", "Red", "Black" },
                    features = new[] { "Compact", "Windproof", "Auto Open" },
                    country_of_origin = "CN"
                }));

            products.Add(CreateProduct(productId++, "SPU-FASH-006", "Puma Ocean Colors Backpack",
                "Stylish Puma backpack", "fashion", "piece", 48, defaultShop.Id, 42, now,
                new
                {
                    brand = "Puma",
                    gender = "unisex",
                    material = "Polyester",
                    colors_available = new[] { "Ocean Blue", "Black", "Grey" },
                    country_of_origin = "VN"
                }));

            products.Add(CreateProduct(productId++, "SPU-FASH-007", "Classic Black Sneakers",
                "Versatile black sneakers", "fashion", "piece", 49, defaultShop.Id, 12, now,
                new
                {
                    brand = "Generic",
                    gender = "unisex",
                    material = "Canvas",
                    sizes_available = new[] { "38", "39", "40", "41", "42", "43", "44" },
                    country_of_origin = "CN"
                }));

            products.Add(CreateProduct(productId++, "SPU-FASH-008", "Crocs Pastels Unicorn Dreams",
                "Whimsical unicorn-themed Crocs", "fashion", "piece", 50, defaultShop.Id, 43, now,
                new
                {
                    brand = "Crocs",
                    gender = "unisex",
                    material = "EVA Foam",
                    sizes_available = new[] { "36", "37", "38", "39", "40", "41", "42" },
                    country_of_origin = "VN"
                }));

            products.Add(CreateProduct(productId++, "SPU-FASH-009", "Puma Crossbody Bag",
                "Compact black crossbody bag", "fashion", "piece", 51, defaultShop.Id, 42, now,
                new
                {
                    brand = "Puma",
                    gender = "unisex",
                    material = "Nylon",
                    colors_available = new[] { "Black", "Navy", "Red" },
                    country_of_origin = "VN"
                }));

            products.Add(CreateProduct(productId++, "SPU-FASH-010", "Yumi Sunny Yellow Backpack",
                "Bright yellow city backpack", "fashion", "piece", 52, defaultShop.Id, 44, now,
                new
                {
                    brand = "Yumi",
                    gender = "women",
                    material = "Canvas",
                    colors_available = new[] { "Yellow", "Pink", "Mint" },
                    country_of_origin = "CN"
                }));

            products.Add(CreateProduct(productId++, "SPU-FASH-011", "Guess Black Leather Bag",
                "Premium black leather handbag", "fashion", "piece", 53, defaultShop.Id, 45, now,
                new
                {
                    brand = "Guess",
                    gender = "women",
                    material = "Genuine Leather",
                    colors_available = new[] { "Black", "Brown", "Beige" },
                    country_of_origin = "CN"
                }));

            products.Add(CreateProduct(productId++, "SPU-FASH-012", "Parfois Woman Flower Backpack",
                "Floral-patterned women's backpack", "fashion", "piece", 54, defaultShop.Id, 46, now,
                new
                {
                    brand = "Parfois",
                    gender = "women",
                    material = "Canvas",
                    pattern = "Floral",
                    country_of_origin = "PT"
                }));

            // ==================== SERVICES (IDs 55-57) ====================
            products.Add(CreateProduct(productId++, "SPU-SERV-001", "UPS Express Shipping",
                "Fast and reliable express shipping service", "services", "service", 55, defaultShop.Id, 47, now,
                new
                {
                    brand = "UPS",
                    service_type = "Express",
                    delivery_time = "1-2 business days",
                    coverage = new[] { "Domestic", "International" },
                    features = new[] { "Tracking", "Insurance", "Signature Required" },
                    country_of_origin = "US"
                }));

            products.Add(CreateProduct(productId++, "SPU-SERV-002", "Gift Cards Loyalty Program",
                "Premium gift card and loyalty rewards", "services", "service", 56, defaultShop.Id, 48, now,
                new
                {
                    brand = "ShopDev",
                    denominations = new[] { "$25", "$50", "$100", "$200" },
                    validity = "12 months",
                    features = new[] { "Redeemable Online", "No Fees", "Transferable" },
                    country_of_origin = "VN"
                }));

            products.Add(CreateProduct(productId++, "SPU-SERV-003", "Sustainable Packaging Service",
                "Eco-friendly packaging and delivery", "services", "service", 57, defaultShop.Id, 49, now,
                new
                {
                    brand = "ShopDev Green",
                    material = "Eco-friendly",
                    certifications = new[] { "FSC Certified", "Recyclable", "Carbon Neutral" },
                    features = new[] { "Biodegradable", "Reusable", "Minimal Waste" },
                    country_of_origin = "VN"
                }));

            // Add all products to context
            await context.SdProducts.AddRangeAsync(products);
            await context.SaveChangesAsync();
        }

        private static SdProduct CreateProduct(long id, string spuNo, string name, string desc,
            string productType, string uom, int sort, long shopId, long brandId, DateTime now, object attrs)
        {
            return new SdProduct
            {
                Id = id,
                SpuNo = spuNo,
                ProductName = name,
                ProductDesc = desc,
                ProductStatus = 1,
                ProductType = productType,
                ProductAttrs = SerializeAttributes(attrs),
                Uom = uom,
                Sort = sort,
                ShopId = shopId,
                BrandId = brandId,
                IsDeleted = false,
                CreatedAt = now,
                UpdatedAt = now
            };
        }

        private static string SerializeAttributes(object attributes)
        {
            try
            {
                return JsonSerializer.Serialize(attributes, new JsonSerializerOptions
                {
                    PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
                    WriteIndented = false
                });
            }
            catch
            {
                return "{}";
            }
        }
    }
}
