using ShopDev.Domain.Entities;

namespace ShopDev.Persistence.Seeders
{
    /// <summary>
    /// Seeds SkuInventories data - Manages stock levels for SKUs at different locations
    /// Strategy:
    /// - Electronics: Premium items with moderate stock (50-300 units) - Higher margins, lower volume
    /// - Food: High volume distribution (200-800 units) - Perishable, need consistent stock
    /// - Fashion: Medium-high stock (100-400 units) - Popular items, multiple locations
    /// - Services: Unlimited/Virtual stock (9999 units) - Digital/service-based
    /// 
    /// Total SKUs: 228 (57 products × 4 SKUs each)
    /// Location Distribution: Based on ProductLocation mappings
    /// </summary>
    public static class SkuInventoriesSeeder
    {
        public static async Task SeedSkuInventoriesAsync(AppDbContext context)
        {
            // Check if SKU inventories already exist
            if (context.SkuInventories.Any())
                return;

            var skuInventories = new List<SkuInventory>();

            // ==================== ELECTRONICS INVENTORY (SKUs 1-96) ====================
            // Product 1: Oculus Quest 2 (4 SKUs) - Premium VR, Locations: 1, 2, 6, 9, 10
            AddSkuToLocations(skuInventories, "SKU-ELEC-001-BK64", new[] { 1L, 2L, 6L, 9L, 10L }, 80, "PCS");
            AddSkuToLocations(skuInventories, "SKU-ELEC-001-BK128", new[] { 1L, 2L, 6L, 9L, 10L }, 70, "PCS");
            AddSkuToLocations(skuInventories, "SKU-ELEC-001-WH64", new[] { 1L, 2L, 6L, 9L, 10L }, 75, "PCS");
            AddSkuToLocations(skuInventories, "SKU-ELEC-001-WH128", new[] { 1L, 2L, 6L, 9L, 10L }, 65, "PCS");

            // Product 2: Nintendo Switch (4 SKUs) - Gaming console, Locations: 1, 2, 6, 9, 10
            AddSkuToLocations(skuInventories, "SKU-ELEC-002-GR", new[] { 1L, 2L, 6L, 9L, 10L }, 120, "PCS");
            AddSkuToLocations(skuInventories, "SKU-ELEC-002-RD", new[] { 1L, 2L, 6L, 9L, 10L }, 110, "PCS");
            AddSkuToLocations(skuInventories, "SKU-ELEC-002-BL", new[] { 1L, 2L, 6L, 9L, 10L }, 100, "PCS");
            AddSkuToLocations(skuInventories, "SKU-ELEC-002-YL", new[] { 1L, 2L, 6L, 9L, 10L }, 90, "PCS");

            // Product 3: Xiaomi WiFi Repeater (4 SKUs) - Network device, Locations: 1, 2, 3, 6, 10
            AddSkuToLocations(skuInventories, "SKU-ELEC-003-WH", new[] { 1L, 2L, 3L, 6L, 10L }, 200, "PCS");
            AddSkuToLocations(skuInventories, "SKU-ELEC-003-BK", new[] { 1L, 2L, 3L, 6L, 10L }, 210, "PCS");
            AddSkuToLocations(skuInventories, "SKU-ELEC-003-GR", new[] { 1L, 2L, 3L, 6L, 10L }, 190, "PCS");
            AddSkuToLocations(skuInventories, "SKU-ELEC-003-PR", new[] { 1L, 2L, 3L, 6L, 10L }, 180, "PCS");

            // Product 4: AMD Ryzen Processors (4 SKUs) - CPU, Locations: 1, 2, 6, 9, 10
            AddSkuToLocations(skuInventories, "SKU-ELEC-004-R7", new[] { 1L, 2L, 6L, 9L, 10L }, 150, "PCS");
            AddSkuToLocations(skuInventories, "SKU-ELEC-004-R9", new[] { 1L, 2L, 6L, 9L, 10L }, 120, "PCS");
            AddSkuToLocations(skuInventories, "SKU-ELEC-004-R5", new[] { 1L, 2L, 6L, 9L, 10L }, 160, "PCS");
            AddSkuToLocations(skuInventories, "SKU-ELEC-004-R7X", new[] { 1L, 2L, 6L, 9L, 10L }, 140, "PCS");

            // Product 5: Aorus Radeon GPU (4 SKUs) - Graphics card, Locations: 1, 2, 6, 9, 10
            AddSkuToLocations(skuInventories, "SKU-ELEC-005-GPU", new[] { 1L, 2L, 6L, 9L, 10L }, 100, "PCS");
            AddSkuToLocations(skuInventories, "SKU-ELEC-005-RX6800", new[] { 1L, 2L, 6L, 9L, 10L }, 80, "PCS");
            AddSkuToLocations(skuInventories, "SKU-ELEC-005-RX6700", new[] { 1L, 2L, 6L, 9L, 10L }, 120, "PCS");
            AddSkuToLocations(skuInventories, "SKU-ELEC-005-RX6900", new[] { 1L, 2L, 6L, 9L, 10L }, 60, "PCS");

            // Product 6: Xbox Series X (4 SKUs) - Gaming console, Locations: 1, 2, 6, 9, 10
            AddSkuToLocations(skuInventories, "SKU-ELEC-006-XBOX", new[] { 1L, 2L, 6L, 9L, 10L }, 95, "PCS");
            AddSkuToLocations(skuInventories, "SKU-ELEC-006-XBOXS", new[] { 1L, 2L, 6L, 9L, 10L }, 125, "PCS");
            AddSkuToLocations(skuInventories, "SKU-ELEC-006-XBOX2TB", new[] { 1L, 2L, 6L, 9L, 10L }, 60, "PCS");
            AddSkuToLocations(skuInventories, "SKU-ELEC-006-XBOXSU", new[] { 1L, 2L, 6L, 9L, 10L }, 105, "PCS");

            // Product 7: Logi Keyboard (4 SKUs) - Input device, Locations: 1, 2, 3, 6, 10
            AddSkuToLocations(skuInventories, "SKU-ELEC-007-KB", new[] { 1L, 2L, 3L, 6L, 10L }, 250, "PCS");
            AddSkuToLocations(skuInventories, "SKU-ELEC-007-KBWH", new[] { 1L, 2L, 3L, 6L, 10L }, 240, "PCS");
            AddSkuToLocations(skuInventories, "SKU-ELEC-007-KBGR", new[] { 1L, 2L, 3L, 6L, 10L }, 230, "PCS");
            AddSkuToLocations(skuInventories, "SKU-ELEC-007-KBSILVER", new[] { 1L, 2L, 3L, 6L, 10L }, 220, "PCS");

            // Product 8: ARTLINE Overlord PC (4 SKUs) - Gaming PC, Locations: 1, 2, 6, 9, 10
            AddSkuToLocations(skuInventories, "SKU-ELEC-008-PC1", new[] { 1L, 2L, 6L, 9L, 10L }, 50, "PCS");
            AddSkuToLocations(skuInventories, "SKU-ELEC-008-PC1-2TB", new[] { 1L, 2L, 6L, 9L, 10L }, 45, "PCS");
            AddSkuToLocations(skuInventories, "SKU-ELEC-008-PC1-64GB", new[] { 1L, 2L, 6L, 9L, 10L }, 40, "PCS");
            AddSkuToLocations(skuInventories, "SKU-ELEC-008-PC1-3090", new[] { 1L, 2L, 6L, 9L, 10L }, 35, "PCS");

            // Product 9: ARTLINE Samurai PC (4 SKUs) - Premium gaming PC, Locations: 1, 2, 6, 9, 10
            AddSkuToLocations(skuInventories, "SKU-ELEC-009-PC2", new[] { 1L, 2L, 6L, 9L, 10L }, 30, "PCS");
            AddSkuToLocations(skuInventories, "SKU-ELEC-009-PC2-4TB", new[] { 1L, 2L, 6L, 9L, 10L }, 28, "PCS");
            AddSkuToLocations(skuInventories, "SKU-ELEC-009-PC2-128GB", new[] { 1L, 2L, 6L, 9L, 10L }, 25, "PCS");
            AddSkuToLocations(skuInventories, "SKU-ELEC-009-PC2-TITAN", new[] { 1L, 2L, 6L, 9L, 10L }, 20, "PCS");

            // Product 10: PlayStation 5 (4 SKUs) - Gaming console, Locations: 1, 2, 6, 9, 10
            AddSkuToLocations(skuInventories, "SKU-ELEC-010-PS5", new[] { 1L, 2L, 6L, 9L, 10L }, 100, "PCS");
            AddSkuToLocations(skuInventories, "SKU-ELEC-010-PS5-BK", new[] { 1L, 2L, 6L, 9L, 10L }, 110, "PCS");
            AddSkuToLocations(skuInventories, "SKU-ELEC-010-PS5-DISC", new[] { 1L, 2L, 6L, 9L, 10L }, 85, "PCS");
            AddSkuToLocations(skuInventories, "SKU-ELEC-010-PS5PRO", new[] { 1L, 2L, 6L, 9L, 10L }, 70, "PCS");

            // Product 11: SteamDeck (4 SKUs) - Portable gaming, Locations: 1, 2, 3, 6, 10
            AddSkuToLocations(skuInventories, "SKU-ELEC-011-SD", new[] { 1L, 2L, 3L, 6L, 10L }, 120, "PCS");
            AddSkuToLocations(skuInventories, "SKU-ELEC-011-SD256", new[] { 1L, 2L, 3L, 6L, 10L }, 100, "PCS");
            AddSkuToLocations(skuInventories, "SKU-ELEC-011-SD512", new[] { 1L, 2L, 3L, 6L, 10L }, 90, "PCS");
            AddSkuToLocations(skuInventories, "SKU-ELEC-011-SD-OLED", new[] { 1L, 2L, 3L, 6L, 10L }, 80, "PCS");

            // Product 12: A4 Naraka Gaming Keyboard (4 SKUs) - Gaming keyboard, Locations: 1, 2, 3, 6, 10
            AddSkuToLocations(skuInventories, "SKU-ELEC-012-KBMECH", new[] { 1L, 2L, 3L, 6L, 10L }, 180, "PCS");
            AddSkuToLocations(skuInventories, "SKU-ELEC-012-KBMECH-BR", new[] { 1L, 2L, 3L, 6L, 10L }, 200, "PCS");
            AddSkuToLocations(skuInventories, "SKU-ELEC-012-KBMECH-BL", new[] { 1L, 2L, 3L, 6L, 10L }, 190, "PCS");
            AddSkuToLocations(skuInventories, "SKU-ELEC-012-KBMECH-RED", new[] { 1L, 2L, 3L, 6L, 10L }, 170, "PCS");

            // Product 13: Triple Camera System (4 SKUs) - Security camera, Locations: 1, 2, 3, 6
            AddSkuToLocations(skuInventories, "SKU-ELEC-013-CAM", new[] { 1L, 2L, 3L, 6L }, 130, "PCS");
            AddSkuToLocations(skuInventories, "SKU-ELEC-013-CAM-4K", new[] { 1L, 2L, 3L, 6L }, 110, "PCS");
            AddSkuToLocations(skuInventories, "SKU-ELEC-013-CAM-8", new[] { 1L, 2L, 3L, 6L }, 90, "PCS");
            AddSkuToLocations(skuInventories, "SKU-ELEC-013-CAM-PRO", new[] { 1L, 2L, 3L, 6L }, 70, "PCS");

            // Product 14: iPhone 13 Pro Max (4 SKUs) - Premium smartphone, Locations: 1, 2, 6, 9, 10
            AddSkuToLocations(skuInventories, "SKU-ELEC-014-IP13PM-GLD", new[] { 1L, 2L, 6L, 9L, 10L }, 85, "PCS");
            AddSkuToLocations(skuInventories, "SKU-ELEC-014-IP13PM-SLV-256", new[] { 1L, 2L, 6L, 9L, 10L }, 95, "PCS");
            AddSkuToLocations(skuInventories, "SKU-ELEC-014-IP13PM-BK", new[] { 1L, 2L, 6L, 9L, 10L }, 88, "PCS");
            AddSkuToLocations(skuInventories, "SKU-ELEC-014-IP13PM-PRP-256", new[] { 1L, 2L, 6L, 9L, 10L }, 80, "PCS");

            // Product 15: Reference Speaker (4 SKUs) - Audio equipment, Locations: 1, 2, 6, 10
            AddSkuToLocations(skuInventories, "SKU-ELEC-015-SPKR", new[] { 1L, 2L, 6L, 10L }, 140, "PCS");
            AddSkuToLocations(skuInventories, "SKU-ELEC-015-SPKR-HI", new[] { 1L, 2L, 6L, 10L }, 120, "PCS");
            AddSkuToLocations(skuInventories, "SKU-ELEC-015-SPKR-BT", new[] { 1L, 2L, 6L, 10L }, 130, "PCS");
            AddSkuToLocations(skuInventories, "SKU-ELEC-015-SPKR-PRO", new[] { 1L, 2L, 6L, 10L }, 100, "PCS");

            // Product 16: ELITE Liquid CPU Cooler (4 SKUs) - Cooling system, Locations: 1, 2, 3, 6, 10
            AddSkuToLocations(skuInventories, "SKU-ELEC-016-COOL", new[] { 1L, 2L, 3L, 6L, 10L }, 220, "PCS");
            AddSkuToLocations(skuInventories, "SKU-ELEC-016-COOL-360", new[] { 1L, 2L, 3L, 6L, 10L }, 210, "PCS");
            AddSkuToLocations(skuInventories, "SKU-ELEC-016-COOL-420", new[] { 1L, 2L, 3L, 6L, 10L }, 200, "PCS");
            AddSkuToLocations(skuInventories, "SKU-ELEC-016-COOL-RGB", new[] { 1L, 2L, 3L, 6L, 10L }, 190, "PCS");

            // Product 17: Smart Watch Sport (4 SKUs) - Wearable, Locations: 1, 2, 3, 5, 6
            AddSkuToLocations(skuInventories, "SKU-ELEC-017-WATCH", new[] { 1L, 2L, 3L, 5L, 6L }, 250, "PCS");
            AddSkuToLocations(skuInventories, "SKU-ELEC-017-WATCH-GOLD", new[] { 1L, 2L, 3L, 5L, 6L }, 220, "PCS");
            AddSkuToLocations(skuInventories, "SKU-ELEC-017-WATCH-SILVER", new[] { 1L, 2L, 3L, 5L, 6L }, 240, "PCS");
            AddSkuToLocations(skuInventories, "SKU-ELEC-017-WATCH-PRO", new[] { 1L, 2L, 3L, 5L, 6L }, 200, "PCS");

            // Product 18: iPhone 12 Pro Max (4 SKUs) - Previous gen smartphone, Locations: 1, 2, 6, 9, 10
            AddSkuToLocations(skuInventories, "SKU-ELEC-018-IP12PM-SLV", new[] { 1L, 2L, 6L, 9L, 10L }, 100, "PCS");
            AddSkuToLocations(skuInventories, "SKU-ELEC-018-IP12PM-GLD", new[] { 1L, 2L, 6L, 9L, 10L }, 90, "PCS");
            AddSkuToLocations(skuInventories, "SKU-ELEC-018-IP12PM-GRY", new[] { 1L, 2L, 6L, 9L, 10L }, 85, "PCS");
            AddSkuToLocations(skuInventories, "SKU-ELEC-018-IP12PM-256GB", new[] { 1L, 2L, 6L, 9L, 10L }, 110, "PCS");

            // Product 19: iPhone 13 Pro Max Gold (4 SKUs) - Premium variant, Locations: 1, 2, 6, 9, 10
            AddSkuToLocations(skuInventories, "SKU-ELEC-019-IP13PM-GLD-512", new[] { 1L, 2L, 6L, 9L, 10L }, 82, "PCS");
            AddSkuToLocations(skuInventories, "SKU-ELEC-019-IP13PM-ROS", new[] { 1L, 2L, 6L, 9L, 10L }, 75, "PCS");
            AddSkuToLocations(skuInventories, "SKU-ELEC-019-IP13PM-BLU", new[] { 1L, 2L, 6L, 9L, 10L }, 78, "PCS");
            AddSkuToLocations(skuInventories, "SKU-ELEC-019-IP13PM-GLD-256", new[] { 1L, 2L, 6L, 9L, 10L }, 92, "PCS");

            // Product 20: HTC VIVE Pro 2 (4 SKUs) - VR headset, Locations: 1, 2, 6, 9
            AddSkuToLocations(skuInventories, "SKU-ELEC-020-VR", new[] { 1L, 2L, 6L, 9L }, 55, "PCS");
            AddSkuToLocations(skuInventories, "SKU-ELEC-020-VR-FOCUS", new[] { 1L, 2L, 6L, 9L }, 65, "PCS");
            AddSkuToLocations(skuInventories, "SKU-ELEC-020-VR-COSMOS", new[] { 1L, 2L, 6L, 9L }, 70, "PCS");
            AddSkuToLocations(skuInventories, "SKU-ELEC-020-VR-PRO-BUNDLE", new[] { 1L, 2L, 6L, 9L }, 45, "PCS");

            // Product 21: Samsung Odyssey G9 (4 SKUs) - Gaming monitor, Locations: 1, 2, 6, 10
            AddSkuToLocations(skuInventories, "SKU-ELEC-021-MON", new[] { 1L, 2L, 6L, 10L }, 75, "PCS");
            AddSkuToLocations(skuInventories, "SKU-ELEC-021-MON-34", new[] { 1L, 2L, 6L, 10L }, 95, "PCS");
            AddSkuToLocations(skuInventories, "SKU-ELEC-021-MON-27", new[] { 1L, 2L, 6L, 10L }, 125, "PCS");
            AddSkuToLocations(skuInventories, "SKU-ELEC-021-MON-32", new[] { 1L, 2L, 6L, 10L }, 85, "PCS");

            // Product 22: HiPad Max Tablet (4 SKUs) - Tablet device, Locations: 1, 2, 3, 6, 10
            AddSkuToLocations(skuInventories, "SKU-ELEC-022-TAB", new[] { 1L, 2L, 3L, 6L, 10L }, 110, "PCS");
            AddSkuToLocations(skuInventories, "SKU-ELEC-022-TAB-128", new[] { 1L, 2L, 3L, 6L, 10L }, 130, "PCS");
            AddSkuToLocations(skuInventories, "SKU-ELEC-022-TAB-512", new[] { 1L, 2L, 3L, 6L, 10L }, 95, "PCS");
            AddSkuToLocations(skuInventories, "SKU-ELEC-022-TAB-PRO", new[] { 1L, 2L, 3L, 6L, 10L }, 80, "PCS");

            // Product 23: Quadcopter Drone (4 SKUs) - Drone device, Locations: 1, 2, 6, 9, 10
            AddSkuToLocations(skuInventories, "SKU-ELEC-023-DRONE", new[] { 1L, 2L, 6L, 9L, 10L }, 65, "PCS");
            AddSkuToLocations(skuInventories, "SKU-ELEC-023-DRONE-8K", new[] { 1L, 2L, 6L, 9L, 10L }, 50, "PCS");
            AddSkuToLocations(skuInventories, "SKU-ELEC-023-DRONE-BASIC", new[] { 1L, 2L, 6L, 9L, 10L }, 85, "PCS");
            AddSkuToLocations(skuInventories, "SKU-ELEC-023-DRONE-STUDIO", new[] { 1L, 2L, 6L, 9L, 10L }, 40, "PCS");

            // Product 24: Acer Laptop (4 SKUs) - Laptop computer, Locations: 1, 2, 6, 10
            AddSkuToLocations(skuInventories, "SKU-ELEC-024-LAPTOP", new[] { 1L, 2L, 6L, 10L }, 70, "PCS");
            AddSkuToLocations(skuInventories, "SKU-ELEC-024-LAPTOP-BK", new[] { 1L, 2L, 6L, 10L }, 65, "PCS");
            AddSkuToLocations(skuInventories, "SKU-ELEC-024-LAPTOP-32GB", new[] { 1L, 2L, 6L, 10L }, 55, "PCS");
            AddSkuToLocations(skuInventories, "SKU-ELEC-024-LAPTOP-4K", new[] { 1L, 2L, 6L, 10L }, 45, "PCS");


            // ==================== FOOD & BEVERAGES INVENTORY (SKUs 97-168) ====================
            // High volume distribution for perishable items

            // Product 25: Egoiste Coffee (4 SKUs) - Locations: 1, 2, 3, 4, 5
            AddSkuToLocations(skuInventories, "SKU-FOOD-001-1KG", new[] { 1L, 2L, 3L, 4L, 5L }, 400, "PKG");
            AddSkuToLocations(skuInventories, "SKU-FOOD-001-500G", new[] { 1L, 2L, 3L, 4L, 5L }, 500, "PKG");
            AddSkuToLocations(skuInventories, "SKU-FOOD-001-DARK", new[] { 1L, 2L, 3L, 4L, 5L }, 380, "PKG");
            AddSkuToLocations(skuInventories, "SKU-FOOD-001-LIGHT", new[] { 1L, 2L, 3L, 4L, 5L }, 420, "PKG");

            // Product 26: Coca Cola (4 SKUs) - High volume beverage, Locations: 1, 2, 3, 4, 5
            AddSkuToLocations(skuInventories, "SKU-FOOD-002-24PK", new[] { 1L, 2L, 3L, 4L, 5L }, 600, "CASE");
            AddSkuToLocations(skuInventories, "SKU-FOOD-002-12PK", new[] { 1L, 2L, 3L, 4L, 5L }, 700, "CASE");
            AddSkuToLocations(skuInventories, "SKU-FOOD-002-ZERO", new[] { 1L, 2L, 3L, 4L, 5L }, 550, "CASE");
            AddSkuToLocations(skuInventories, "SKU-FOOD-002-CHERRY", new[] { 1L, 2L, 3L, 4L, 5L }, 480, "CASE");

            // Product 27: Spry Chewing Gum (4 SKUs) - Locations: 1, 2, 3, 4, 5
            AddSkuToLocations(skuInventories, "SKU-FOOD-003-100PK", new[] { 1L, 2L, 3L, 4L, 5L }, 800, "PKG");
            AddSkuToLocations(skuInventories, "SKU-FOOD-003-50PK", new[] { 1L, 2L, 3L, 4L, 5L }, 900, "PKG");
            AddSkuToLocations(skuInventories, "SKU-FOOD-003-CINNAMON", new[] { 1L, 2L, 3L, 4L, 5L }, 750, "PKG");
            AddSkuToLocations(skuInventories, "SKU-FOOD-003-SPEARMINT", new[] { 1L, 2L, 3L, 4L, 5L }, 800, "PKG");

            // Product 28: Monster Energy (4 SKUs) - Energy drink, Locations: 1, 2, 3, 4, 5
            AddSkuToLocations(skuInventories, "SKU-FOOD-004-12PK", new[] { 1L, 2L, 3L, 4L, 5L }, 500, "CASE");
            AddSkuToLocations(skuInventories, "SKU-FOOD-004-ORIGINAL", new[] { 1L, 2L, 3L, 4L, 5L }, 550, "CASE");
            AddSkuToLocations(skuInventories, "SKU-FOOD-004-ULTRA", new[] { 1L, 2L, 3L, 4L, 5L }, 480, "CASE");
            AddSkuToLocations(skuInventories, "SKU-FOOD-004-IMPORT", new[] { 1L, 2L, 3L, 4L, 5L }, 350, "CASE");

            // Product 29: Evian Water (4 SKUs) - Mineral water, Locations: 1, 2, 3, 4, 5
            AddSkuToLocations(skuInventories, "SKU-FOOD-005-24PK", new[] { 1L, 2L, 3L, 4L, 5L }, 1000, "CASE");
            AddSkuToLocations(skuInventories, "SKU-FOOD-005-1L", new[] { 1L, 2L, 3L, 4L, 5L }, 1200, "BTL");
            AddSkuToLocations(skuInventories, "SKU-FOOD-005-1.5L", new[] { 1L, 2L, 3L, 4L, 5L }, 900, "BTL");
            AddSkuToLocations(skuInventories, "SKU-FOOD-005-12PK-1L", new[] { 1L, 2L, 3L, 4L, 5L }, 800, "CASE");

            // Product 30: Schweppes (4 SKUs) - Soft drink, Locations: 1, 2, 3, 4, 5
            AddSkuToLocations(skuInventories, "SKU-FOOD-006-24PK", new[] { 1L, 2L, 3L, 4L, 5L }, 550, "CASE");
            AddSkuToLocations(skuInventories, "SKU-FOOD-006-TONIC", new[] { 1L, 2L, 3L, 4L, 5L }, 600, "CASE");
            AddSkuToLocations(skuInventories, "SKU-FOOD-006-GINGER", new[] { 1L, 2L, 3L, 4L, 5L }, 500, "CASE");
            AddSkuToLocations(skuInventories, "SKU-FOOD-006-MIX", new[] { 1L, 2L, 3L, 4L, 5L }, 450, "CASE");

            // Product 31: Dolce Gusto (4 SKUs) - Coffee capsules, Locations: 1, 2, 3, 4, 5
            AddSkuToLocations(skuInventories, "SKU-FOOD-007-16PK", new[] { 1L, 2L, 3L, 4L, 5L }, 350, "BOX");
            AddSkuToLocations(skuInventories, "SKU-FOOD-007-LATTE", new[] { 1L, 2L, 3L, 4L, 5L }, 380, "BOX");
            AddSkuToLocations(skuInventories, "SKU-FOOD-007-ESPRESSO", new[] { 1L, 2L, 3L, 4L, 5L }, 320, "BOX");
            AddSkuToLocations(skuInventories, "SKU-FOOD-007-BUNDLE", new[] { 1L, 2L, 3L, 4L, 5L }, 250, "BOX");

            // Product 32: BeGood Quinoa (4 SKUs) - Superfood, Locations: 1, 2, 3, 4, 5
            AddSkuToLocations(skuInventories, "SKU-FOOD-008-500G", new[] { 1L, 2L, 3L, 4L, 5L }, 300, "PKG");
            AddSkuToLocations(skuInventories, "SKU-FOOD-008-1KG", new[] { 1L, 2L, 3L, 4L, 5L }, 250, "PKG");
            AddSkuToLocations(skuInventories, "SKU-FOOD-008-WHITE", new[] { 1L, 2L, 3L, 4L, 5L }, 280, "PKG");
            AddSkuToLocations(skuInventories, "SKU-FOOD-008-MIX", new[] { 1L, 2L, 3L, 4L, 5L }, 270, "PKG");

            // Product 33: Nordic Oats (4 SKUs) - Breakfast cereal, Locations: 1, 2, 3, 4, 5
            AddSkuToLocations(skuInventories, "SKU-FOOD-009-1KG", new[] { 1L, 2L, 3L, 4L, 5L }, 450, "PKG");
            AddSkuToLocations(skuInventories, "SKU-FOOD-009-500G", new[] { 1L, 2L, 3L, 4L, 5L }, 500, "PKG");
            AddSkuToLocations(skuInventories, "SKU-FOOD-009-ORGANIC", new[] { 1L, 2L, 3L, 4L, 5L }, 350, "PKG");
            AddSkuToLocations(skuInventories, "SKU-FOOD-009-2KG", new[] { 1L, 2L, 3L, 4L, 5L }, 300, "PKG");

            // Product 34: Jacobs Coffee (4 SKUs) - Instant coffee, Locations: 1, 2, 3, 4, 5
            AddSkuToLocations(skuInventories, "SKU-FOOD-010-500G", new[] { 1L, 2L, 3L, 4L, 5L }, 400, "JAR");
            AddSkuToLocations(skuInventories, "SKU-FOOD-010-CAPPUCCINO", new[] { 1L, 2L, 3L, 4L, 5L }, 380, "JAR");
            AddSkuToLocations(skuInventories, "SKU-FOOD-010-CLASSIC", new[] { 1L, 2L, 3L, 4L, 5L }, 420, "JAR");
            AddSkuToLocations(skuInventories, "SKU-FOOD-010-LATTE", new[] { 1L, 2L, 3L, 4L, 5L }, 390, "JAR");

            // Product 35: Goodwill Olive Oil (4 SKUs) - Cooking oil, Locations: 1, 2, 3, 4, 5
            AddSkuToLocations(skuInventories, "SKU-FOOD-011-5L", new[] { 1L, 2L, 3L, 4L, 5L }, 200, "BTL");
            AddSkuToLocations(skuInventories, "SKU-FOOD-011-1L", new[] { 1L, 2L, 3L, 4L, 5L }, 350, "BTL");
            AddSkuToLocations(skuInventories, "SKU-FOOD-011-500ML", new[] { 1L, 2L, 3L, 4L, 5L }, 450, "BTL");
            AddSkuToLocations(skuInventories, "SKU-FOOD-011-3L", new[] { 1L, 2L, 3L, 4L, 5L }, 280, "BTL");

            // Product 36: Pergale Jam (4 SKUs) - Preserves, Locations: 1, 2, 3, 4, 5
            AddSkuToLocations(skuInventories, "SKU-FOOD-012-1KG", new[] { 1L, 2L, 3L, 4L, 5L }, 320, "JAR");
            AddSkuToLocations(skuInventories, "SKU-FOOD-012-400G", new[] { 1L, 2L, 3L, 4L, 5L }, 380, "JAR");
            AddSkuToLocations(skuInventories, "SKU-FOOD-012-RASPBERRY", new[] { 1L, 2L, 3L, 4L, 5L }, 310, "JAR");
            AddSkuToLocations(skuInventories, "SKU-FOOD-012-BLUEBERRY", new[] { 1L, 2L, 3L, 4L, 5L }, 290, "JAR");

            // Product 37: Skittles (4 SKUs) - Candy, Locations: 1, 2, 3, 4, 5
            AddSkuToLocations(skuInventories, "SKU-FOOD-013-FAMILY", new[] { 1L, 2L, 3L, 4L, 5L }, 600, "BAG");
            AddSkuToLocations(skuInventories, "SKU-FOOD-013-SINGLE", new[] { 1L, 2L, 3L, 4L, 5L }, 1000, "BAG");
            AddSkuToLocations(skuInventories, "SKU-FOOD-013-TROPICAL", new[] { 1L, 2L, 3L, 4L, 5L }, 500, "BAG");
            AddSkuToLocations(skuInventories, "SKU-FOOD-013-WILDBERRY", new[] { 1L, 2L, 3L, 4L, 5L }, 480, "BAG");

            // Product 38: Jelly Bean (4 SKUs) - Candy, Locations: 1, 2, 3, 4, 5
            AddSkuToLocations(skuInventories, "SKU-FOOD-014-CUP", new[] { 1L, 2L, 3L, 4L, 5L }, 700, "CUP");
            AddSkuToLocations(skuInventories, "SKU-FOOD-014-BULK", new[] { 1L, 2L, 3L, 4L, 5L }, 400, "BAG");
            AddSkuToLocations(skuInventories, "SKU-FOOD-014-SOUR", new[] { 1L, 2L, 3L, 4L, 5L }, 650, "BAG");
            AddSkuToLocations(skuInventories, "SKU-FOOD-014-TROPICAL", new[] { 1L, 2L, 3L, 4L, 5L }, 600, "BAG");

            // Product 39: M&M (4 SKUs) - Chocolate candy, Locations: 1, 2, 3, 4, 5
            AddSkuToLocations(skuInventories, "SKU-FOOD-015-1KG", new[] { 1L, 2L, 3L, 4L, 5L }, 500, "BAG");
            AddSkuToLocations(skuInventories, "SKU-FOOD-015-PLAIN", new[] { 1L, 2L, 3L, 4L, 5L }, 520, "BAG");
            AddSkuToLocations(skuInventories, "SKU-FOOD-015-CRISPY", new[] { 1L, 2L, 3L, 4L, 5L }, 480, "BAG");
            AddSkuToLocations(skuInventories, "SKU-FOOD-015-500G", new[] { 1L, 2L, 3L, 4L, 5L }, 600, "BAG");

            // Product 40: Guylian (4 SKUs) - Belgian chocolate, Locations: 1, 2, 3, 4, 5
            AddSkuToLocations(skuInventories, "SKU-FOOD-016-BOX", new[] { 1L, 2L, 3L, 4L, 5L }, 250, "BOX");
            AddSkuToLocations(skuInventories, "SKU-FOOD-016-DOUBLE", new[] { 1L, 2L, 3L, 4L, 5L }, 180, "BOX");
            AddSkuToLocations(skuInventories, "SKU-FOOD-016-DARK", new[] { 1L, 2L, 3L, 4L, 5L }, 220, "BOX");
            AddSkuToLocations(skuInventories, "SKU-FOOD-016-ASSORTED", new[] { 1L, 2L, 3L, 4L, 5L }, 200, "BOX");

            // Product 41: Chocolat Napoleon (4 SKUs) - Truffles, Locations: 1, 2, 3, 4, 5
            AddSkuToLocations(skuInventories, "SKU-FOOD-017-BOX", new[] { 1L, 2L, 3L, 4L, 5L }, 280, "BOX");
            AddSkuToLocations(skuInventories, "SKU-FOOD-017-24PC", new[] { 1L, 2L, 3L, 4L, 5L }, 220, "BOX");
            AddSkuToLocations(skuInventories, "SKU-FOOD-017-DARK", new[] { 1L, 2L, 3L, 4L, 5L }, 240, "BOX");
            AddSkuToLocations(skuInventories, "SKU-FOOD-017-SUPREME", new[] { 1L, 2L, 3L, 4L, 5L }, 150, "BOX");

            // Product 42: Ferrero Rocher (4 SKUs) - Hazelnut chocolate, Locations: 1, 2, 3, 4, 5
            AddSkuToLocations(skuInventories, "SKU-FOOD-018-16PK", new[] { 1L, 2L, 3L, 4L, 5L }, 600, "BOX");
            AddSkuToLocations(skuInventories, "SKU-FOOD-018-24PK", new[] { 1L, 2L, 3L, 4L, 5L }, 500, "BOX");
            AddSkuToLocations(skuInventories, "SKU-FOOD-018-DARK", new[] { 1L, 2L, 3L, 4L, 5L }, 450, "BOX");
            AddSkuToLocations(skuInventories, "SKU-FOOD-018-BOX", new[] { 1L, 2L, 3L, 4L, 5L }, 380, "BOX");


            // ==================== FASHION INVENTORY (SKUs 169-216) ====================
            // Medium-high volume distribution across broad locations

            // Product 43: Levis Backpack (4 SKUs) - Locations: 1, 2, 3, 4, 5, 6, 7, 8
            AddSkuToLocations(skuInventories, "SKU-FASH-001-BK", new[] { 1L, 2L, 3L, 4L, 5L, 6L, 7L, 8L }, 300, "PCS");
            AddSkuToLocations(skuInventories, "SKU-FASH-001-NAVY", new[] { 1L, 2L, 3L, 4L, 5L, 6L, 7L, 8L }, 280, "PCS");
            AddSkuToLocations(skuInventories, "SKU-FASH-001-KHAKI", new[] { 1L, 2L, 3L, 4L, 5L, 6L, 7L, 8L }, 260, "PCS");
            AddSkuToLocations(skuInventories, "SKU-FASH-001-40L", new[] { 1L, 2L, 3L, 4L, 5L, 6L, 7L, 8L }, 200, "PCS");

            // Product 44: SNSY Sandals (4 SKUs) - Locations: 1, 2, 3, 4, 5, 6, 7, 8
            AddSkuToLocations(skuInventories, "SKU-FASH-002-RD-36", new[] { 1L, 2L, 3L, 4L, 5L, 6L, 7L, 8L }, 350, "PAIR");
            AddSkuToLocations(skuInventories, "SKU-FASH-002-RD-38", new[] { 1L, 2L, 3L, 4L, 5L, 6L, 7L, 8L }, 360, "PAIR");
            AddSkuToLocations(skuInventories, "SKU-FASH-002-RD-40", new[] { 1L, 2L, 3L, 4L, 5L, 6L, 7L, 8L }, 320, "PAIR");
            AddSkuToLocations(skuInventories, "SKU-FASH-002-BK", new[] { 1L, 2L, 3L, 4L, 5L, 6L, 7L, 8L }, 400, "PAIR");

            // Product 45: Levis Hoodie (4 SKUs) - Locations: 1, 2, 3, 4, 5, 6, 7, 8
            AddSkuToLocations(skuInventories, "SKU-FASH-003-RD-S", new[] { 1L, 2L, 3L, 4L, 5L, 6L, 7L, 8L }, 250, "PCS");
            AddSkuToLocations(skuInventories, "SKU-FASH-003-RD-M", new[] { 1L, 2L, 3L, 4L, 5L, 6L, 7L, 8L }, 280, "PCS");
            AddSkuToLocations(skuInventories, "SKU-FASH-003-RD-L", new[] { 1L, 2L, 3L, 4L, 5L, 6L, 7L, 8L }, 240, "PCS");
            AddSkuToLocations(skuInventories, "SKU-FASH-003-BLK", new[] { 1L, 2L, 3L, 4L, 5L, 6L, 7L, 8L }, 320, "PCS");

            // Product 46: Traum Hat (4 SKUs) - Locations: 1, 2, 3, 4, 5, 6, 7, 8
            AddSkuToLocations(skuInventories, "SKU-FASH-004-GRF-BK", new[] { 1L, 2L, 3L, 4L, 5L, 6L, 7L, 8L }, 450, "PCS");
            AddSkuToLocations(skuInventories, "SKU-FASH-004-GRF-WHI", new[] { 1L, 2L, 3L, 4L, 5L, 6L, 7L, 8L }, 420, "PCS");
            AddSkuToLocations(skuInventories, "SKU-FASH-004-GRF-RED", new[] { 1L, 2L, 3L, 4L, 5L, 6L, 7L, 8L }, 400, "PCS");
            AddSkuToLocations(skuInventories, "SKU-FASH-004-CLASSIC", new[] { 1L, 2L, 3L, 4L, 5L, 6L, 7L, 8L }, 500, "PCS");

            // Product 47: Traum Umbrella (4 SKUs) - Locations: 1, 2, 3, 4, 5, 6, 7, 8
            AddSkuToLocations(skuInventories, "SKU-FASH-005-YL", new[] { 1L, 2L, 3L, 4L, 5L, 6L, 7L, 8L }, 380, "PCS");
            AddSkuToLocations(skuInventories, "SKU-FASH-005-BL", new[] { 1L, 2L, 3L, 4L, 5L, 6L, 7L, 8L }, 360, "PCS");
            AddSkuToLocations(skuInventories, "SKU-FASH-005-RED", new[] { 1L, 2L, 3L, 4L, 5L, 6L, 7L, 8L }, 370, "PCS");
            AddSkuToLocations(skuInventories, "SKU-FASH-005-AUTO", new[] { 1L, 2L, 3L, 4L, 5L, 6L, 7L, 8L }, 280, "PCS");

            // Product 48: Puma Backpack (4 SKUs) - Locations: 1, 2, 3, 4, 5, 6, 7, 8
            AddSkuToLocations(skuInventories, "SKU-FASH-006-OC", new[] { 1L, 2L, 3L, 4L, 5L, 6L, 7L, 8L }, 320, "PCS");
            AddSkuToLocations(skuInventories, "SKU-FASH-006-BK", new[] { 1L, 2L, 3L, 4L, 5L, 6L, 7L, 8L }, 340, "PCS");
            AddSkuToLocations(skuInventories, "SKU-FASH-006-GR", new[] { 1L, 2L, 3L, 4L, 5L, 6L, 7L, 8L }, 300, "PCS");
            AddSkuToLocations(skuInventories, "SKU-FASH-006-LARGE", new[] { 1L, 2L, 3L, 4L, 5L, 6L, 7L, 8L }, 220, "PCS");

            // Product 49: Classic Sneakers (4 SKUs) - Locations: 1, 2, 3, 4, 5, 6, 7, 8
            AddSkuToLocations(skuInventories, "SKU-FASH-007-BK-38", new[] { 1L, 2L, 3L, 4L, 5L, 6L, 7L, 8L }, 400, "PAIR");
            AddSkuToLocations(skuInventories, "SKU-FASH-007-BK-42", new[] { 1L, 2L, 3L, 4L, 5L, 6L, 7L, 8L }, 380, "PAIR");
            AddSkuToLocations(skuInventories, "SKU-FASH-007-WH", new[] { 1L, 2L, 3L, 4L, 5L, 6L, 7L, 8L }, 420, "PAIR");
            AddSkuToLocations(skuInventories, "SKU-FASH-007-NAVY", new[] { 1L, 2L, 3L, 4L, 5L, 6L, 7L, 8L }, 390, "PAIR");

            // Product 50: Crocs Unicorn (4 SKUs) - Locations: 1, 2, 3, 4, 5, 6, 7, 8
            AddSkuToLocations(skuInventories, "SKU-FASH-008-UNI-35", new[] { 1L, 2L, 3L, 4L, 5L, 6L, 7L, 8L }, 280, "PAIR");
            AddSkuToLocations(skuInventories, "SKU-FASH-008-UNI-38", new[] { 1L, 2L, 3L, 4L, 5L, 6L, 7L, 8L }, 300, "PAIR");
            AddSkuToLocations(skuInventories, "SKU-FASH-008-UNI-41", new[] { 1L, 2L, 3L, 4L, 5L, 6L, 7L, 8L }, 270, "PAIR");
            AddSkuToLocations(skuInventories, "SKU-FASH-008-FLAMINGO", new[] { 1L, 2L, 3L, 4L, 5L, 6L, 7L, 8L }, 290, "PAIR");

            // Product 51: Puma Crossbody (4 SKUs) - Locations: 1, 2, 3, 4, 5, 6, 7, 8
            AddSkuToLocations(skuInventories, "SKU-FASH-009-BK", new[] { 1L, 2L, 3L, 4L, 5L, 6L, 7L, 8L }, 350, "PCS");
            AddSkuToLocations(skuInventories, "SKU-FASH-009-RED", new[] { 1L, 2L, 3L, 4L, 5L, 6L, 7L, 8L }, 320, "PCS");
            AddSkuToLocations(skuInventories, "SKU-FASH-009-NAVY", new[] { 1L, 2L, 3L, 4L, 5L, 6L, 7L, 8L }, 330, "PCS");
            AddSkuToLocations(skuInventories, "SKU-FASH-009-MEDIUM", new[] { 1L, 2L, 3L, 4L, 5L, 6L, 7L, 8L }, 280, "PCS");

            // Product 52: Yumi City Backpack (4 SKUs) - Locations: 1, 2, 3, 4, 5, 6, 7, 8
            AddSkuToLocations(skuInventories, "SKU-FASH-010-YL", new[] { 1L, 2L, 3L, 4L, 5L, 6L, 7L, 8L }, 310, "PCS");
            AddSkuToLocations(skuInventories, "SKU-FASH-010-PINK", new[] { 1L, 2L, 3L, 4L, 5L, 6L, 7L, 8L }, 290, "PCS");
            AddSkuToLocations(skuInventories, "SKU-FASH-010-MINT", new[] { 1L, 2L, 3L, 4L, 5L, 6L, 7L, 8L }, 300, "PCS");
            AddSkuToLocations(skuInventories, "SKU-FASH-010-LARGE", new[] { 1L, 2L, 3L, 4L, 5L, 6L, 7L, 8L }, 220, "PCS");

            // Product 53: Guess Leather Bag (4 SKUs) - Locations: 1, 2, 3, 4, 5, 6, 7, 8
            AddSkuToLocations(skuInventories, "SKU-FASH-011-BK", new[] { 1L, 2L, 3L, 4L, 5L, 6L, 7L, 8L }, 240, "PCS");
            AddSkuToLocations(skuInventories, "SKU-FASH-011-BROWN", new[] { 1L, 2L, 3L, 4L, 5L, 6L, 7L, 8L }, 220, "PCS");
            AddSkuToLocations(skuInventories, "SKU-FASH-011-BEIGE", new[] { 1L, 2L, 3L, 4L, 5L, 6L, 7L, 8L }, 200, "PCS");
            AddSkuToLocations(skuInventories, "SKU-FASH-011-RED", new[] { 1L, 2L, 3L, 4L, 5L, 6L, 7L, 8L }, 180, "PCS");

            // Product 54: Parfois Backpack (4 SKUs) - Locations: 1, 2, 3, 4, 5, 6, 7, 8
            AddSkuToLocations(skuInventories, "SKU-FASH-012-FLR", new[] { 1L, 2L, 3L, 4L, 5L, 6L, 7L, 8L }, 270, "PCS");
            AddSkuToLocations(skuInventories, "SKU-FASH-012-ROSE", new[] { 1L, 2L, 3L, 4L, 5L, 6L, 7L, 8L }, 260, "PCS");
            AddSkuToLocations(skuInventories, "SKU-FASH-012-SUNFLOWER", new[] { 1L, 2L, 3L, 4L, 5L, 6L, 7L, 8L }, 250, "PCS");
            AddSkuToLocations(skuInventories, "SKU-FASH-012-VINTAGE", new[] { 1L, 2L, 3L, 4L, 5L, 6L, 7L, 8L }, 200, "PCS");


            // ==================== SERVICES INVENTORY (SKUs 217-228) ====================
            // Virtual/unlimited stock for services

            // Product 55: UPS Shipping (4 SKUs) - Locations: 1, 2, 6
            AddSkuToLocations(skuInventories, "SKU-SERV-001-EXP", new[] { 1L, 2L, 6L }, 9999, "UNIT");
            AddSkuToLocations(skuInventories, "SKU-SERV-001-STANDARD", new[] { 1L, 2L, 6L }, 9999, "UNIT");
            AddSkuToLocations(skuInventories, "SKU-SERV-001-OVERNIGHT", new[] { 1L, 2L, 6L }, 9999, "UNIT");
            AddSkuToLocations(skuInventories, "SKU-SERV-001-INTL", new[] { 1L, 2L, 6L }, 9999, "UNIT");

            // Product 56: Gift Cards (4 SKUs) - Locations: 1, 2, 6
            AddSkuToLocations(skuInventories, "SKU-SERV-002-25", new[] { 1L, 2L, 6L }, 9999, "UNIT");
            AddSkuToLocations(skuInventories, "SKU-SERV-002-50", new[] { 1L, 2L, 6L }, 9999, "UNIT");
            AddSkuToLocations(skuInventories, "SKU-SERV-002-100", new[] { 1L, 2L, 6L }, 9999, "UNIT");
            AddSkuToLocations(skuInventories, "SKU-SERV-002-200", new[] { 1L, 2L, 6L }, 9999, "UNIT");
            // Product 57: Extended Warranty (4 SKUs) - Locations: 1, 2, 6
            AddSkuToLocations(skuInventories, "SKU-SERV-003-PKG", new[] { 1L, 2L, 6L }, 9999, "UNIT");
            AddSkuToLocations(skuInventories, "SKU-SERV-003-PREMIUM", new[] { 1L, 2L, 6L }, 9999, "UNIT");
            AddSkuToLocations(skuInventories, "SKU-SERV-003-BUSINESS", new[] { 1L, 2L, 6L }, 9999, "UNIT");
            AddSkuToLocations(skuInventories, "SKU-SERV-003-DELUXE", new[] { 1L, 2L, 6L }, 9999, "UNIT");

            await context.SkuInventories.AddRangeAsync(skuInventories);
            await context.SaveChangesAsync();
        }
        private static void AddSkuToLocations(List<SkuInventory> skuInventories, string skuNo, long[] locationIds, int stock, string uom)
        {
            foreach (var locationId in locationIds)
            {
                skuInventories.Add(new SkuInventory
                {
                    SkuNo = skuNo,
                    LocationId = locationId,
                    Stock = stock,
                    Uom = uom
                });
            }
        }
    }
}


