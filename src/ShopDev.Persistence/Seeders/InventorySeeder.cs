using ShopDev.Domain.Entities;

namespace ShopDev.Persistence.Seeders
{
    /// <summary>
    /// Seeds Inventory data - Manages stock levels for Products/SKUs at different Shops/Stores
    /// Strategy:
    /// - Electronics: Premium items with moderate stock (50-300 units) - Higher margins, lower volume
    /// - Food: High volume distribution (200-800 units) - Perishable, need consistent stock
    /// - Fashion: Medium-high stock (100-400 units) - Popular items, multiple locations
    /// - Services: Unlimited/Virtual stock (9999 units) - Digital/service-based
    /// 
    /// Total Products: 57 (Electronics: 1-24, Food: 25-42, Fashion: 43-54, Services: 55-57)
    /// Each product has 4 SKUs, so total SKUs: 228
    /// </summary>
    public static class InventorySeeder
    {
        public static async Task SeedInventoryAsync(AppDbContext context)
        {
            // Check if inventory already exists
            if (context.Inventories.Any())
                return;

            var now = DateTime.Now;
            var inventories = new List<Inventory>();
            long inventoryId = 1;

            // Default user for inventory creation
            long defaultUserId = 1;

            // Default shop ID (from SdProductSeeder)
            long defaultShopId = 1;

            // ==================== ELECTRONICS INVENTORY (Products 1-24, SKUs 1-96) ====================

            // Product 1: Oculus Quest 2 VR Headset (4 SKUs: 1-4)
            inventories.Add(CreateInventory(inventoryId++, 1, 1, defaultShopId, null, defaultUserId, 80, now));
            inventories.Add(CreateInventory(inventoryId++, 1, 2, defaultShopId, null, defaultUserId, 70, now));
            inventories.Add(CreateInventory(inventoryId++, 1, 3, defaultShopId, null, defaultUserId, 75, now));
            inventories.Add(CreateInventory(inventoryId++, 1, 4, defaultShopId, null, defaultUserId, 65, now));

            // Product 2: Nintendo Switch Gaming Console (4 SKUs: 5-8)
            inventories.Add(CreateInventory(inventoryId++, 2, 5, defaultShopId, null, defaultUserId, 120, now));
            inventories.Add(CreateInventory(inventoryId++, 2, 6, defaultShopId, null, defaultUserId, 110, now));
            inventories.Add(CreateInventory(inventoryId++, 2, 7, defaultShopId, null, defaultUserId, 100, now));
            inventories.Add(CreateInventory(inventoryId++, 2, 8, defaultShopId, null, defaultUserId, 90, now));

            // Product 3: Xiaomi WiFi Repeater Pro (4 SKUs: 9-12)
            inventories.Add(CreateInventory(inventoryId++, 3, 9, defaultShopId, null, defaultUserId, 200, now));
            inventories.Add(CreateInventory(inventoryId++, 3, 10, defaultShopId, null, defaultUserId, 210, now));
            inventories.Add(CreateInventory(inventoryId++, 3, 11, defaultShopId, null, defaultUserId, 190, now));
            inventories.Add(CreateInventory(inventoryId++, 3, 12, defaultShopId, null, defaultUserId, 180, now));

            // Product 4: AMD Ryzen Processors (4 SKUs: 13-16)
            inventories.Add(CreateInventory(inventoryId++, 4, 13, defaultShopId, null, defaultUserId, 150, now));
            inventories.Add(CreateInventory(inventoryId++, 4, 14, defaultShopId, null, defaultUserId, 120, now));
            inventories.Add(CreateInventory(inventoryId++, 4, 15, defaultShopId, null, defaultUserId, 160, now));
            inventories.Add(CreateInventory(inventoryId++, 4, 16, defaultShopId, null, defaultUserId, 140, now));

            // Product 5: Aorus Radeon GPU (4 SKUs: 17-20)
            inventories.Add(CreateInventory(inventoryId++, 5, 17, defaultShopId, null, defaultUserId, 100, now));
            inventories.Add(CreateInventory(inventoryId++, 5, 18, defaultShopId, null, defaultUserId, 80, now));
            inventories.Add(CreateInventory(inventoryId++, 5, 19, defaultShopId, null, defaultUserId, 120, now));
            inventories.Add(CreateInventory(inventoryId++, 5, 20, defaultShopId, null, defaultUserId, 60, now));

            // Product 6: Xbox Series X (4 SKUs: 21-24)
            inventories.Add(CreateInventory(inventoryId++, 6, 21, defaultShopId, null, defaultUserId, 95, now));
            inventories.Add(CreateInventory(inventoryId++, 6, 22, defaultShopId, null, defaultUserId, 125, now));
            inventories.Add(CreateInventory(inventoryId++, 6, 23, defaultShopId, null, defaultUserId, 60, now));
            inventories.Add(CreateInventory(inventoryId++, 6, 24, defaultShopId, null, defaultUserId, 105, now));

            // Product 7: Logi Keyboard (4 SKUs: 25-28)
            inventories.Add(CreateInventory(inventoryId++, 7, 25, defaultShopId, null, defaultUserId, 250, now));
            inventories.Add(CreateInventory(inventoryId++, 7, 26, defaultShopId, null, defaultUserId, 240, now));
            inventories.Add(CreateInventory(inventoryId++, 7, 27, defaultShopId, null, defaultUserId, 230, now));
            inventories.Add(CreateInventory(inventoryId++, 7, 28, defaultShopId, null, defaultUserId, 220, now));

            // Product 8: ARTLINE Overlord PC (4 SKUs: 29-32)
            inventories.Add(CreateInventory(inventoryId++, 8, 29, defaultShopId, null, defaultUserId, 50, now));
            inventories.Add(CreateInventory(inventoryId++, 8, 30, defaultShopId, null, defaultUserId, 45, now));
            inventories.Add(CreateInventory(inventoryId++, 8, 31, defaultShopId, null, defaultUserId, 40, now));
            inventories.Add(CreateInventory(inventoryId++, 8, 32, defaultShopId, null, defaultUserId, 35, now));

            // Product 9: ARTLINE Samurai PC (4 SKUs: 33-36)
            inventories.Add(CreateInventory(inventoryId++, 9, 33, defaultShopId, null, defaultUserId, 30, now));
            inventories.Add(CreateInventory(inventoryId++, 9, 34, defaultShopId, null, defaultUserId, 28, now));
            inventories.Add(CreateInventory(inventoryId++, 9, 35, defaultShopId, null, defaultUserId, 25, now));
            inventories.Add(CreateInventory(inventoryId++, 9, 36, defaultShopId, null, defaultUserId, 20, now));

            // Product 10: PlayStation 5 (4 SKUs: 37-40)
            inventories.Add(CreateInventory(inventoryId++, 10, 37, defaultShopId, null, defaultUserId, 100, now));
            inventories.Add(CreateInventory(inventoryId++, 10, 38, defaultShopId, null, defaultUserId, 110, now));
            inventories.Add(CreateInventory(inventoryId++, 10, 39, defaultShopId, null, defaultUserId, 85, now));
            inventories.Add(CreateInventory(inventoryId++, 10, 40, defaultShopId, null, defaultUserId, 70, now));

            // Product 11: SteamDeck (4 SKUs: 41-44)
            inventories.Add(CreateInventory(inventoryId++, 11, 41, defaultShopId, null, defaultUserId, 120, now));
            inventories.Add(CreateInventory(inventoryId++, 11, 42, defaultShopId, null, defaultUserId, 100, now));
            inventories.Add(CreateInventory(inventoryId++, 11, 43, defaultShopId, null, defaultUserId, 90, now));
            inventories.Add(CreateInventory(inventoryId++, 11, 44, defaultShopId, null, defaultUserId, 80, now));

            // Product 12: A4 Naraka Gaming Keyboard (4 SKUs: 45-48)
            inventories.Add(CreateInventory(inventoryId++, 12, 45, defaultShopId, null, defaultUserId, 180, now));
            inventories.Add(CreateInventory(inventoryId++, 12, 46, defaultShopId, null, defaultUserId, 200, now));
            inventories.Add(CreateInventory(inventoryId++, 12, 47, defaultShopId, null, defaultUserId, 190, now));
            inventories.Add(CreateInventory(inventoryId++, 12, 48, defaultShopId, null, defaultUserId, 170, now));

            // Product 13: Triple Camera System (4 SKUs: 49-52)
            inventories.Add(CreateInventory(inventoryId++, 13, 49, defaultShopId, null, defaultUserId, 130, now));
            inventories.Add(CreateInventory(inventoryId++, 13, 50, defaultShopId, null, defaultUserId, 110, now));
            inventories.Add(CreateInventory(inventoryId++, 13, 51, defaultShopId, null, defaultUserId, 90, now));
            inventories.Add(CreateInventory(inventoryId++, 13, 52, defaultShopId, null, defaultUserId, 70, now));

            // Product 14: iPhone 13 Pro Max (4 SKUs: 53-56)
            inventories.Add(CreateInventory(inventoryId++, 14, 53, defaultShopId, null, defaultUserId, 85, now));
            inventories.Add(CreateInventory(inventoryId++, 14, 54, defaultShopId, null, defaultUserId, 95, now));
            inventories.Add(CreateInventory(inventoryId++, 14, 55, defaultShopId, null, defaultUserId, 88, now));
            inventories.Add(CreateInventory(inventoryId++, 14, 56, defaultShopId, null, defaultUserId, 80, now));

            // Product 15: Reference Speaker (4 SKUs: 57-60)
            inventories.Add(CreateInventory(inventoryId++, 15, 57, defaultShopId, null, defaultUserId, 140, now));
            inventories.Add(CreateInventory(inventoryId++, 15, 58, defaultShopId, null, defaultUserId, 120, now));
            inventories.Add(CreateInventory(inventoryId++, 15, 59, defaultShopId, null, defaultUserId, 130, now));
            inventories.Add(CreateInventory(inventoryId++, 15, 60, defaultShopId, null, defaultUserId, 100, now));

            // Product 16: ELITE Liquid CPU Cooler (4 SKUs: 61-64)
            inventories.Add(CreateInventory(inventoryId++, 16, 61, defaultShopId, null, defaultUserId, 220, now));
            inventories.Add(CreateInventory(inventoryId++, 16, 62, defaultShopId, null, defaultUserId, 210, now));
            inventories.Add(CreateInventory(inventoryId++, 16, 63, defaultShopId, null, defaultUserId, 200, now));
            inventories.Add(CreateInventory(inventoryId++, 16, 64, defaultShopId, null, defaultUserId, 190, now));

            // Product 17: Smart Watch Sport (4 SKUs: 65-68)
            inventories.Add(CreateInventory(inventoryId++, 17, 65, defaultShopId, null, defaultUserId, 250, now));
            inventories.Add(CreateInventory(inventoryId++, 17, 66, defaultShopId, null, defaultUserId, 220, now));
            inventories.Add(CreateInventory(inventoryId++, 17, 67, defaultShopId, null, defaultUserId, 240, now));
            inventories.Add(CreateInventory(inventoryId++, 17, 68, defaultShopId, null, defaultUserId, 200, now));

            // Product 18: iPhone 12 Pro Max (4 SKUs: 69-72)
            inventories.Add(CreateInventory(inventoryId++, 18, 69, defaultShopId, null, defaultUserId, 100, now));
            inventories.Add(CreateInventory(inventoryId++, 18, 70, defaultShopId, null, defaultUserId, 90, now));
            inventories.Add(CreateInventory(inventoryId++, 18, 71, defaultShopId, null, defaultUserId, 85, now));
            inventories.Add(CreateInventory(inventoryId++, 18, 72, defaultShopId, null, defaultUserId, 110, now));

            // Product 19: iPhone 13 Pro Max Gold (4 SKUs: 73-76)
            inventories.Add(CreateInventory(inventoryId++, 19, 73, defaultShopId, null, defaultUserId, 82, now));
            inventories.Add(CreateInventory(inventoryId++, 19, 74, defaultShopId, null, defaultUserId, 75, now));
            inventories.Add(CreateInventory(inventoryId++, 19, 75, defaultShopId, null, defaultUserId, 78, now));
            inventories.Add(CreateInventory(inventoryId++, 19, 76, defaultShopId, null, defaultUserId, 92, now));

            // Product 20: HTC VIVE Pro 2 (4 SKUs: 77-80)
            inventories.Add(CreateInventory(inventoryId++, 20, 77, defaultShopId, null, defaultUserId, 55, now));
            inventories.Add(CreateInventory(inventoryId++, 20, 78, defaultShopId, null, defaultUserId, 65, now));
            inventories.Add(CreateInventory(inventoryId++, 20, 79, defaultShopId, null, defaultUserId, 70, now));
            inventories.Add(CreateInventory(inventoryId++, 20, 80, defaultShopId, null, defaultUserId, 45, now));

            // Product 21: Samsung Odyssey G9 (4 SKUs: 81-84)
            inventories.Add(CreateInventory(inventoryId++, 21, 81, defaultShopId, null, defaultUserId, 75, now));
            inventories.Add(CreateInventory(inventoryId++, 21, 82, defaultShopId, null, defaultUserId, 95, now));
            inventories.Add(CreateInventory(inventoryId++, 21, 83, defaultShopId, null, defaultUserId, 125, now));
            inventories.Add(CreateInventory(inventoryId++, 21, 84, defaultShopId, null, defaultUserId, 85, now));

            // Product 22: HiPad Max Tablet (4 SKUs: 85-88)
            inventories.Add(CreateInventory(inventoryId++, 22, 85, defaultShopId, null, defaultUserId, 110, now));
            inventories.Add(CreateInventory(inventoryId++, 22, 86, defaultShopId, null, defaultUserId, 130, now));
            inventories.Add(CreateInventory(inventoryId++, 22, 87, defaultShopId, null, defaultUserId, 95, now));
            inventories.Add(CreateInventory(inventoryId++, 22, 88, defaultShopId, null, defaultUserId, 80, now));

            // Product 23: Quadcopter Drone (4 SKUs: 89-92)
            inventories.Add(CreateInventory(inventoryId++, 23, 89, defaultShopId, null, defaultUserId, 65, now));
            inventories.Add(CreateInventory(inventoryId++, 23, 90, defaultShopId, null, defaultUserId, 50, now));
            inventories.Add(CreateInventory(inventoryId++, 23, 91, defaultShopId, null, defaultUserId, 85, now));
            inventories.Add(CreateInventory(inventoryId++, 23, 92, defaultShopId, null, defaultUserId, 40, now));

            // Product 24: Acer Laptop (4 SKUs: 93-96)
            inventories.Add(CreateInventory(inventoryId++, 24, 93, defaultShopId, null, defaultUserId, 70, now));
            inventories.Add(CreateInventory(inventoryId++, 24, 94, defaultShopId, null, defaultUserId, 65, now));
            inventories.Add(CreateInventory(inventoryId++, 24, 95, defaultShopId, null, defaultUserId, 55, now));
            inventories.Add(CreateInventory(inventoryId++, 24, 96, defaultShopId, null, defaultUserId, 45, now));


            // ==================== FOOD & BEVERAGES INVENTORY (Products 25-42, SKUs 97-168) ====================
            // High volume distribution for perishable items

            // Product 25: Egoiste Coffee (4 SKUs: 97-100)
            inventories.Add(CreateInventory(inventoryId++, 25, 97, defaultShopId, null, defaultUserId, 400, now));
            inventories.Add(CreateInventory(inventoryId++, 25, 98, defaultShopId, null, defaultUserId, 500, now));
            inventories.Add(CreateInventory(inventoryId++, 25, 99, defaultShopId, null, defaultUserId, 380, now));
            inventories.Add(CreateInventory(inventoryId++, 25, 100, defaultShopId, null, defaultUserId, 420, now));

            // Product 26: Coca Cola (4 SKUs: 101-104)
            inventories.Add(CreateInventory(inventoryId++, 26, 101, defaultShopId, null, defaultUserId, 600, now));
            inventories.Add(CreateInventory(inventoryId++, 26, 102, defaultShopId, null, defaultUserId, 700, now));
            inventories.Add(CreateInventory(inventoryId++, 26, 103, defaultShopId, null, defaultUserId, 550, now));
            inventories.Add(CreateInventory(inventoryId++, 26, 104, defaultShopId, null, defaultUserId, 480, now));

            // Product 27: Spry Chewing Gum (4 SKUs: 105-108)
            inventories.Add(CreateInventory(inventoryId++, 27, 105, defaultShopId, null, defaultUserId, 800, now));
            inventories.Add(CreateInventory(inventoryId++, 27, 106, defaultShopId, null, defaultUserId, 900, now));
            inventories.Add(CreateInventory(inventoryId++, 27, 107, defaultShopId, null, defaultUserId, 750, now));
            inventories.Add(CreateInventory(inventoryId++, 27, 108, defaultShopId, null, defaultUserId, 800, now));

            // Product 28: Monster Energy (4 SKUs: 109-112)
            inventories.Add(CreateInventory(inventoryId++, 28, 109, defaultShopId, null, defaultUserId, 500, now));
            inventories.Add(CreateInventory(inventoryId++, 28, 110, defaultShopId, null, defaultUserId, 550, now));
            inventories.Add(CreateInventory(inventoryId++, 28, 111, defaultShopId, null, defaultUserId, 480, now));
            inventories.Add(CreateInventory(inventoryId++, 28, 112, defaultShopId, null, defaultUserId, 350, now));

            // Product 29: Evian Water (4 SKUs: 113-116)
            inventories.Add(CreateInventory(inventoryId++, 29, 113, defaultShopId, null, defaultUserId, 1000, now));
            inventories.Add(CreateInventory(inventoryId++, 29, 114, defaultShopId, null, defaultUserId, 1200, now));
            inventories.Add(CreateInventory(inventoryId++, 29, 115, defaultShopId, null, defaultUserId, 900, now));
            inventories.Add(CreateInventory(inventoryId++, 29, 116, defaultShopId, null, defaultUserId, 800, now));

            // Product 30: Schweppes (4 SKUs: 117-120)
            inventories.Add(CreateInventory(inventoryId++, 30, 117, defaultShopId, null, defaultUserId, 550, now));
            inventories.Add(CreateInventory(inventoryId++, 30, 118, defaultShopId, null, defaultUserId, 600, now));
            inventories.Add(CreateInventory(inventoryId++, 30, 119, defaultShopId, null, defaultUserId, 500, now));
            inventories.Add(CreateInventory(inventoryId++, 30, 120, defaultShopId, null, defaultUserId, 450, now));

            // Product 31: Dolce Gusto (4 SKUs: 121-124)
            inventories.Add(CreateInventory(inventoryId++, 31, 121, defaultShopId, null, defaultUserId, 350, now));
            inventories.Add(CreateInventory(inventoryId++, 31, 122, defaultShopId, null, defaultUserId, 380, now));
            inventories.Add(CreateInventory(inventoryId++, 31, 123, defaultShopId, null, defaultUserId, 320, now));
            inventories.Add(CreateInventory(inventoryId++, 31, 124, defaultShopId, null, defaultUserId, 250, now));

            // Product 32: BeGood Quinoa (4 SKUs: 125-128)
            inventories.Add(CreateInventory(inventoryId++, 32, 125, defaultShopId, null, defaultUserId, 300, now));
            inventories.Add(CreateInventory(inventoryId++, 32, 126, defaultShopId, null, defaultUserId, 250, now));
            inventories.Add(CreateInventory(inventoryId++, 32, 127, defaultShopId, null, defaultUserId, 280, now));
            inventories.Add(CreateInventory(inventoryId++, 32, 128, defaultShopId, null, defaultUserId, 270, now));

            // Product 33: Nordic Oats (4 SKUs: 129-132)
            inventories.Add(CreateInventory(inventoryId++, 33, 129, defaultShopId, null, defaultUserId, 450, now));
            inventories.Add(CreateInventory(inventoryId++, 33, 130, defaultShopId, null, defaultUserId, 500, now));
            inventories.Add(CreateInventory(inventoryId++, 33, 131, defaultShopId, null, defaultUserId, 350, now));
            inventories.Add(CreateInventory(inventoryId++, 33, 132, defaultShopId, null, defaultUserId, 300, now));

            // Product 34: Jacobs Coffee (4 SKUs: 133-136)
            inventories.Add(CreateInventory(inventoryId++, 34, 133, defaultShopId, null, defaultUserId, 400, now));
            inventories.Add(CreateInventory(inventoryId++, 34, 134, defaultShopId, null, defaultUserId, 380, now));
            inventories.Add(CreateInventory(inventoryId++, 34, 135, defaultShopId, null, defaultUserId, 420, now));
            inventories.Add(CreateInventory(inventoryId++, 34, 136, defaultShopId, null, defaultUserId, 390, now));

            // Product 35: Goodwill Olive Oil (4 SKUs: 137-140)
            inventories.Add(CreateInventory(inventoryId++, 35, 137, defaultShopId, null, defaultUserId, 200, now));
            inventories.Add(CreateInventory(inventoryId++, 35, 138, defaultShopId, null, defaultUserId, 350, now));
            inventories.Add(CreateInventory(inventoryId++, 35, 139, defaultShopId, null, defaultUserId, 450, now));
            inventories.Add(CreateInventory(inventoryId++, 35, 140, defaultShopId, null, defaultUserId, 280, now));

            // Product 36: Pergale Jam (4 SKUs: 141-144)
            inventories.Add(CreateInventory(inventoryId++, 36, 141, defaultShopId, null, defaultUserId, 320, now));
            inventories.Add(CreateInventory(inventoryId++, 36, 142, defaultShopId, null, defaultUserId, 380, now));
            inventories.Add(CreateInventory(inventoryId++, 36, 143, defaultShopId, null, defaultUserId, 310, now));
            inventories.Add(CreateInventory(inventoryId++, 36, 144, defaultShopId, null, defaultUserId, 290, now));

            // Product 37: Skittles (4 SKUs: 145-148)
            inventories.Add(CreateInventory(inventoryId++, 37, 145, defaultShopId, null, defaultUserId, 600, now));
            inventories.Add(CreateInventory(inventoryId++, 37, 146, defaultShopId, null, defaultUserId, 1000, now));
            inventories.Add(CreateInventory(inventoryId++, 37, 147, defaultShopId, null, defaultUserId, 500, now));
            inventories.Add(CreateInventory(inventoryId++, 37, 148, defaultShopId, null, defaultUserId, 480, now));

            // Product 38: Jelly Bean (4 SKUs: 149-152)
            inventories.Add(CreateInventory(inventoryId++, 38, 149, defaultShopId, null, defaultUserId, 700, now));
            inventories.Add(CreateInventory(inventoryId++, 38, 150, defaultShopId, null, defaultUserId, 400, now));
            inventories.Add(CreateInventory(inventoryId++, 38, 151, defaultShopId, null, defaultUserId, 650, now));
            inventories.Add(CreateInventory(inventoryId++, 38, 152, defaultShopId, null, defaultUserId, 600, now));

            // Product 39: M&M (4 SKUs: 153-156)
            inventories.Add(CreateInventory(inventoryId++, 39, 153, defaultShopId, null, defaultUserId, 500, now));
            inventories.Add(CreateInventory(inventoryId++, 39, 154, defaultShopId, null, defaultUserId, 520, now));
            inventories.Add(CreateInventory(inventoryId++, 39, 155, defaultShopId, null, defaultUserId, 480, now));
            inventories.Add(CreateInventory(inventoryId++, 39, 156, defaultShopId, null, defaultUserId, 600, now));

            // Product 40: Guylian (4 SKUs: 157-160)
            inventories.Add(CreateInventory(inventoryId++, 40, 157, defaultShopId, null, defaultUserId, 250, now));
            inventories.Add(CreateInventory(inventoryId++, 40, 158, defaultShopId, null, defaultUserId, 180, now));
            inventories.Add(CreateInventory(inventoryId++, 40, 159, defaultShopId, null, defaultUserId, 220, now));
            inventories.Add(CreateInventory(inventoryId++, 40, 160, defaultShopId, null, defaultUserId, 200, now));

            // Product 41: Chocolat Napoleon (4 SKUs: 161-164)
            inventories.Add(CreateInventory(inventoryId++, 41, 161, defaultShopId, null, defaultUserId, 280, now));
            inventories.Add(CreateInventory(inventoryId++, 41, 162, defaultShopId, null, defaultUserId, 220, now));
            inventories.Add(CreateInventory(inventoryId++, 41, 163, defaultShopId, null, defaultUserId, 240, now));
            inventories.Add(CreateInventory(inventoryId++, 41, 164, defaultShopId, null, defaultUserId, 150, now));

            // Product 42: Ferrero Rocher (4 SKUs: 165-168)
            inventories.Add(CreateInventory(inventoryId++, 42, 165, defaultShopId, null, defaultUserId, 600, now));
            inventories.Add(CreateInventory(inventoryId++, 42, 166, defaultShopId, null, defaultUserId, 500, now));
            inventories.Add(CreateInventory(inventoryId++, 42, 167, defaultShopId, null, defaultUserId, 450, now));
            inventories.Add(CreateInventory(inventoryId++, 42, 168, defaultShopId, null, defaultUserId, 380, now));


            // ==================== FASHION INVENTORY (Products 43-54, SKUs 169-216) ====================
            // Medium-high volume distribution

            // Product 43: Levis Backpack (4 SKUs: 169-172)
            inventories.Add(CreateInventory(inventoryId++, 43, 169, defaultShopId, null, defaultUserId, 300, now));
            inventories.Add(CreateInventory(inventoryId++, 43, 170, defaultShopId, null, defaultUserId, 280, now));
            inventories.Add(CreateInventory(inventoryId++, 43, 171, defaultShopId, null, defaultUserId, 260, now));
            inventories.Add(CreateInventory(inventoryId++, 43, 172, defaultShopId, null, defaultUserId, 200, now));

            // Product 44: SNSY Sandals (4 SKUs: 173-176)
            inventories.Add(CreateInventory(inventoryId++, 44, 173, defaultShopId, null, defaultUserId, 350, now));
            inventories.Add(CreateInventory(inventoryId++, 44, 174, defaultShopId, null, defaultUserId, 360, now));
            inventories.Add(CreateInventory(inventoryId++, 44, 175, defaultShopId, null, defaultUserId, 320, now));
            inventories.Add(CreateInventory(inventoryId++, 44, 176, defaultShopId, null, defaultUserId, 400, now));

            // Product 45: Levis Hoodie (4 SKUs: 177-180)
            inventories.Add(CreateInventory(inventoryId++, 45, 177, defaultShopId, null, defaultUserId, 250, now));
            inventories.Add(CreateInventory(inventoryId++, 45, 178, defaultShopId, null, defaultUserId, 280, now));
            inventories.Add(CreateInventory(inventoryId++, 45, 179, defaultShopId, null, defaultUserId, 240, now));
            inventories.Add(CreateInventory(inventoryId++, 45, 180, defaultShopId, null, defaultUserId, 320, now));

            // Product 46: Traum Hat (4 SKUs: 181-184)
            inventories.Add(CreateInventory(inventoryId++, 46, 181, defaultShopId, null, defaultUserId, 450, now));
            inventories.Add(CreateInventory(inventoryId++, 46, 182, defaultShopId, null, defaultUserId, 420, now));
            inventories.Add(CreateInventory(inventoryId++, 46, 183, defaultShopId, null, defaultUserId, 400, now));
            inventories.Add(CreateInventory(inventoryId++, 46, 184, defaultShopId, null, defaultUserId, 500, now));

            // Product 47: Traum Umbrella (4 SKUs: 185-188)
            inventories.Add(CreateInventory(inventoryId++, 47, 185, defaultShopId, null, defaultUserId, 380, now));
            inventories.Add(CreateInventory(inventoryId++, 47, 186, defaultShopId, null, defaultUserId, 360, now));
            inventories.Add(CreateInventory(inventoryId++, 47, 187, defaultShopId, null, defaultUserId, 370, now));
            inventories.Add(CreateInventory(inventoryId++, 47, 188, defaultShopId, null, defaultUserId, 280, now));

            // Product 48: Puma Backpack (4 SKUs: 189-192)
            inventories.Add(CreateInventory(inventoryId++, 48, 189, defaultShopId, null, defaultUserId, 320, now));
            inventories.Add(CreateInventory(inventoryId++, 48, 190, defaultShopId, null, defaultUserId, 340, now));
            inventories.Add(CreateInventory(inventoryId++, 48, 191, defaultShopId, null, defaultUserId, 300, now));
            inventories.Add(CreateInventory(inventoryId++, 48, 192, defaultShopId, null, defaultUserId, 220, now));

            // Product 49: Classic Sneakers (4 SKUs: 193-196)
            inventories.Add(CreateInventory(inventoryId++, 49, 193, defaultShopId, null, defaultUserId, 400, now));
            inventories.Add(CreateInventory(inventoryId++, 49, 194, defaultShopId, null, defaultUserId, 380, now));
            inventories.Add(CreateInventory(inventoryId++, 49, 195, defaultShopId, null, defaultUserId, 420, now));
            inventories.Add(CreateInventory(inventoryId++, 49, 196, defaultShopId, null, defaultUserId, 390, now));

            // Product 50: Crocs Unicorn (4 SKUs: 197-200)
            inventories.Add(CreateInventory(inventoryId++, 50, 197, defaultShopId, null, defaultUserId, 280, now));
            inventories.Add(CreateInventory(inventoryId++, 50, 198, defaultShopId, null, defaultUserId, 300, now));
            inventories.Add(CreateInventory(inventoryId++, 50, 199, defaultShopId, null, defaultUserId, 270, now));
            inventories.Add(CreateInventory(inventoryId++, 50, 200, defaultShopId, null, defaultUserId, 290, now));

            // Product 51: Puma Crossbody (4 SKUs: 201-204)
            inventories.Add(CreateInventory(inventoryId++, 51, 201, defaultShopId, null, defaultUserId, 350, now));
            inventories.Add(CreateInventory(inventoryId++, 51, 202, defaultShopId, null, defaultUserId, 320, now));
            inventories.Add(CreateInventory(inventoryId++, 51, 203, defaultShopId, null, defaultUserId, 330, now));
            inventories.Add(CreateInventory(inventoryId++, 51, 204, defaultShopId, null, defaultUserId, 280, now));

            // Product 52: Yumi City Backpack (4 SKUs: 205-208)
            inventories.Add(CreateInventory(inventoryId++, 52, 205, defaultShopId, null, defaultUserId, 310, now));
            inventories.Add(CreateInventory(inventoryId++, 52, 206, defaultShopId, null, defaultUserId, 290, now));
            inventories.Add(CreateInventory(inventoryId++, 52, 207, defaultShopId, null, defaultUserId, 300, now));
            inventories.Add(CreateInventory(inventoryId++, 52, 208, defaultShopId, null, defaultUserId, 220, now));

            // Product 53: Guess Leather Bag (4 SKUs: 209-212)
            inventories.Add(CreateInventory(inventoryId++, 53, 209, defaultShopId, null, defaultUserId, 240, now));
            inventories.Add(CreateInventory(inventoryId++, 53, 210, defaultShopId, null, defaultUserId, 220, now));
            inventories.Add(CreateInventory(inventoryId++, 53, 211, defaultShopId, null, defaultUserId, 200, now));
            inventories.Add(CreateInventory(inventoryId++, 53, 212, defaultShopId, null, defaultUserId, 180, now));

            // Product 54: Parfois Backpack (4 SKUs: 213-216)
            inventories.Add(CreateInventory(inventoryId++, 54, 213, defaultShopId, null, defaultUserId, 270, now));
            inventories.Add(CreateInventory(inventoryId++, 54, 214, defaultShopId, null, defaultUserId, 260, now));
            inventories.Add(CreateInventory(inventoryId++, 54, 215, defaultShopId, null, defaultUserId, 250, now));
            inventories.Add(CreateInventory(inventoryId++, 54, 216, defaultShopId, null, defaultUserId, 200, now));


            // ==================== SERVICES INVENTORY (Products 55-57, SKUs 217-228) ====================
            // Virtual/unlimited stock for services

            // Product 55: UPS Shipping (4 SKUs: 217-220)
            inventories.Add(CreateInventory(inventoryId++, 55, 217, defaultShopId, null, defaultUserId, 9999, now));
            inventories.Add(CreateInventory(inventoryId++, 55, 218, defaultShopId, null, defaultUserId, 9999, now));
            inventories.Add(CreateInventory(inventoryId++, 55, 219, defaultShopId, null, defaultUserId, 9999, now));
            inventories.Add(CreateInventory(inventoryId++, 55, 220, defaultShopId, null, defaultUserId, 9999, now));

            // Product 56: Gift Cards (4 SKUs: 221-224)
            inventories.Add(CreateInventory(inventoryId++, 56, 221, defaultShopId, null, defaultUserId, 9999, now));
            inventories.Add(CreateInventory(inventoryId++, 56, 222, defaultShopId, null, defaultUserId, 9999, now));
            inventories.Add(CreateInventory(inventoryId++, 56, 223, defaultShopId, null, defaultUserId, 9999, now));
            inventories.Add(CreateInventory(inventoryId++, 56, 224, defaultShopId, null, defaultUserId, 9999, now));

            // Product 57: Sustainable Packaging (4 SKUs: 225-228)
            inventories.Add(CreateInventory(inventoryId++, 57, 225, defaultShopId, null, defaultUserId, 9999, now));
            inventories.Add(CreateInventory(inventoryId++, 57, 226, defaultShopId, null, defaultUserId, 9999, now));
            inventories.Add(CreateInventory(inventoryId++, 57, 227, defaultShopId, null, defaultUserId, 9999, now));
            inventories.Add(CreateInventory(inventoryId++, 57, 228, defaultShopId, null, defaultUserId, 9999, now));

            await context.Inventories.AddRangeAsync(inventories);
            await context.SaveChangesAsync();
        }

        private static Inventory CreateInventory(long id, long productId, long skuId, long shopId, long? storeId, long userCreated, int stock, DateTime now)
        {
            return new Inventory
            {
                Id = id,
                ProductId = productId,
                SkuId = skuId,
                ShopId = shopId,
                StoreId = storeId,
                UserCreated = userCreated,
                InvenStock = stock,
                CreatedAt = now,
                UpdatedAt = now
            };
        }
    }
}
