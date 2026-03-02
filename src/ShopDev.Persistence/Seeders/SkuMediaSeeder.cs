using ShopDev.Domain.Entities;

namespace ShopDev.Persistence.Seeders
{
    /// <summary>
    /// Seeds SkuMedia data
    /// Maps SKUs to their image/video media files
    /// Total: 250+ SKUs with media coverage
    /// </summary>
    public static class SkuMediaSeeder
    {
        public static async Task SeedSkuMediaAsync(AppDbContext context)
        {
            // Check if SKU media already exists
            if (context.SkuMedias.Any())
                return;

            var now = DateTime.UtcNow;
            var skuMedias = new List<SkuMedia>();

            // ==================== ELECTRONICS MEDIA (SKU mapping) ====================

            // Product 1: Oculus Quest 2 - 4 SKUs
            skuMedias.Add(CreateSkuMedia("SKU-ELEC-001-BK64", "image", "uploads/products/electronics/1.webp", "uploads/products/electronics/1-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-ELEC-001-BK128", "image", "uploads/products/electronics/1.webp", "uploads/products/electronics/1-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-ELEC-001-WH64", "image", "uploads/products/electronics/1.webp", "uploads/products/electronics/1-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-ELEC-001-WH128", "image", "uploads/products/electronics/1.webp", "uploads/products/electronics/1-thumb.webp", now));

            // Product 2: Nintendo Switch - 4 SKUs
            skuMedias.Add(CreateSkuMedia("SKU-ELEC-002-GR", "image", "uploads/products/electronics/2.webp", "uploads/products/electronics/2-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-ELEC-002-RD", "image", "uploads/products/electronics/2.webp", "uploads/products/electronics/2-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-ELEC-002-BL", "image", "uploads/products/electronics/2.webp", "uploads/products/electronics/2-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-ELEC-002-YL", "image", "uploads/products/electronics/2.webp", "uploads/products/electronics/2-thumb.webp", now));

            // Product 3: Xiaomi WiFI Repeater - 4 SKUs
            skuMedias.Add(CreateSkuMedia("SKU-ELEC-003-WH", "image", "uploads/products/electronics/3.webp", "uploads/products/electronics/3-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-ELEC-003-BK", "image", "uploads/products/electronics/3.webp", "uploads/products/electronics/3-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-ELEC-003-GR", "image", "uploads/products/electronics/3.webp", "uploads/products/electronics/3-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-ELEC-003-PR", "image", "uploads/products/electronics/3.webp", "uploads/products/electronics/3-thumb.webp", now));

            // Product 4: AMD Ryzen Processor - 4 SKUs
            skuMedias.Add(CreateSkuMedia("SKU-ELEC-004-R7", "image", "uploads/products/electronics/4.webp", "uploads/products/electronics/4-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-ELEC-004-R9", "image", "uploads/products/electronics/4.webp", "uploads/products/electronics/4-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-ELEC-004-R5", "image", "uploads/products/electronics/4.webp", "uploads/products/electronics/4-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-ELEC-004-R7X", "image", "uploads/products/electronics/4.webp", "uploads/products/electronics/4-thumb.webp", now));

            // Product 5: Aorus Radeon RX GPU - 4 SKUs
            skuMedias.Add(CreateSkuMedia("SKU-ELEC-005-GPU", "image", "uploads/products/electronics/5.webp", "uploads/products/electronics/5-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-ELEC-005-RX6800", "image", "uploads/products/electronics/5.webp", "uploads/products/electronics/5-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-ELEC-005-RX6700", "image", "uploads/products/electronics/5.webp", "uploads/products/electronics/5-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-ELEC-005-RX6900", "image", "uploads/products/electronics/5.webp", "uploads/products/electronics/5-thumb.webp", now));

            // Product 6: Xbox Series - 4 SKUs
            skuMedias.Add(CreateSkuMedia("SKU-ELEC-006-XBOX", "image", "uploads/products/electronics/6.webp", "uploads/products/electronics/6-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-ELEC-006-XBOXS", "image", "uploads/products/electronics/6.webp", "uploads/products/electronics/6-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-ELEC-006-XBOX2TB", "image", "uploads/products/electronics/6.webp", "uploads/products/electronics/6-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-ELEC-006-XBOXSU", "image", "uploads/products/electronics/6.webp", "uploads/products/electronics/6-thumb.webp", now));

            // Product 7: Logi Wireless Keyboard - 4 SKUs
            skuMedias.Add(CreateSkuMedia("SKU-ELEC-007-KB", "image", "uploads/products/electronics/7.webp", "uploads/products/electronics/7-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-ELEC-007-KBWH", "image", "uploads/products/electronics/7.webp", "uploads/products/electronics/7-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-ELEC-007-KBGR", "image", "uploads/products/electronics/7.webp", "uploads/products/electronics/7-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-ELEC-007-KBSILVER", "image", "uploads/products/electronics/7.webp", "uploads/products/electronics/7-thumb.webp", now));

            // Product 8: ARTLINE Overlord Gaming PC - 4 SKUs
            skuMedias.Add(CreateSkuMedia("SKU-ELEC-008-PC1", "image", "uploads/products/electronics/8.webp", "uploads/products/electronics/8-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-ELEC-008-PC1-2TB", "image", "uploads/products/electronics/8.webp", "uploads/products/electronics/8-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-ELEC-008-PC1-64GB", "image", "uploads/products/electronics/8.webp", "uploads/products/electronics/8-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-ELEC-008-PC1-3090", "image", "uploads/products/electronics/8.webp", "uploads/products/electronics/8-thumb.webp", now));

            // Product 9: ARTLINE Samurai Gaming PC - 4 SKUs
            skuMedias.Add(CreateSkuMedia("SKU-ELEC-009-PC2", "image", "uploads/products/electronics/9.webp", "uploads/products/electronics/9-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-ELEC-009-PC2-4TB", "image", "uploads/products/electronics/9.webp", "uploads/products/electronics/9-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-ELEC-009-PC2-128GB", "image", "uploads/products/electronics/9.webp", "uploads/products/electronics/9-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-ELEC-009-PC2-TITAN", "image", "uploads/products/electronics/9.webp", "uploads/products/electronics/9-thumb.webp", now));

            // Product 10: PlayStation 5 - 4 SKUs
            skuMedias.Add(CreateSkuMedia("SKU-ELEC-010-PS5", "image", "uploads/products/electronics/10.webp", "uploads/products/electronics/10-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-ELEC-010-PS5-BK", "image", "uploads/products/electronics/10.webp", "uploads/products/electronics/10-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-ELEC-010-PS5-DISC", "image", "uploads/products/electronics/10.webp", "uploads/products/electronics/10-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-ELEC-010-PS5PRO", "image", "uploads/products/electronics/10.webp", "uploads/products/electronics/10-thumb.webp", now));

            // Product 11: SteamDeck - 4 SKUs
            skuMedias.Add(CreateSkuMedia("SKU-ELEC-011-SD", "image", "uploads/products/electronics/11.webp", "uploads/products/electronics/11-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-ELEC-011-SD256", "image", "uploads/products/electronics/11.webp", "uploads/products/electronics/11-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-ELEC-011-SD512", "image", "uploads/products/electronics/11.webp", "uploads/products/electronics/11-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-ELEC-011-SD-OLED", "image", "uploads/products/electronics/11.webp", "uploads/products/electronics/11-thumb.webp", now));

            // Product 12: A4 Naraka Gaming Pro Keyboard - 4 SKUs
            skuMedias.Add(CreateSkuMedia("SKU-ELEC-012-KBMECH", "image", "uploads/products/electronics/12.webp", "uploads/products/electronics/12-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-ELEC-012-KBMECH-BR", "image", "uploads/products/electronics/12.webp", "uploads/products/electronics/12-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-ELEC-012-KBMECH-BL", "image", "uploads/products/electronics/12.webp", "uploads/products/electronics/12-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-ELEC-012-KBMECH-RED", "image", "uploads/products/electronics/12.webp", "uploads/products/electronics/12-thumb.webp", now));

            // Product 13: Triple Camera Security - 4 SKUs
            skuMedias.Add(CreateSkuMedia("SKU-ELEC-013-CAM", "image", "uploads/products/electronics/13.webp", "uploads/products/electronics/13-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-ELEC-013-CAM-4K", "image", "uploads/products/electronics/13.webp", "uploads/products/electronics/13-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-ELEC-013-CAM-8", "image", "uploads/products/electronics/13.webp", "uploads/products/electronics/13-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-ELEC-013-CAM-PRO", "image", "uploads/products/electronics/13.webp", "uploads/products/electronics/13-thumb.webp", now));

            // Product 14: iPhone 13 Pro Max - 4 SKUs
            skuMedias.Add(CreateSkuMedia("SKU-ELEC-014-IP13PM-GLD", "image", "uploads/products/electronics/14.webp", "uploads/products/electronics/14-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-ELEC-014-IP13PM-SLV-256", "image", "uploads/products/electronics/14.webp", "uploads/products/electronics/14-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-ELEC-014-IP13PM-BK", "image", "uploads/products/electronics/14.webp", "uploads/products/electronics/14-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-ELEC-014-IP13PM-PRP-256", "image", "uploads/products/electronics/14.webp", "uploads/products/electronics/14-thumb.webp", now));

            // Product 15: Reference Premiere Monitor Speakers - 4 SKUs
            skuMedias.Add(CreateSkuMedia("SKU-ELEC-015-SPKR", "image", "uploads/products/electronics/15.webp", "uploads/products/electronics/15-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-ELEC-015-SPKR-HI", "image", "uploads/products/electronics/15.webp", "uploads/products/electronics/15-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-ELEC-015-SPKR-BT", "image", "uploads/products/electronics/15.webp", "uploads/products/electronics/15-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-ELEC-015-SPKR-PRO", "image", "uploads/products/electronics/15.webp", "uploads/products/electronics/15-thumb.webp", now));

            // Product 16: ELITE LCD Liquid CPU Cooler - 4 SKUs
            skuMedias.Add(CreateSkuMedia("SKU-ELEC-016-COOL", "image", "uploads/products/electronics/16.webp", "uploads/products/electronics/16-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-ELEC-016-COOL-360", "image", "uploads/products/electronics/16.webp", "uploads/products/electronics/16-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-ELEC-016-COOL-420", "image", "uploads/products/electronics/16.webp", "uploads/products/electronics/16-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-ELEC-016-COOL-RGB", "image", "uploads/products/electronics/16.webp", "uploads/products/electronics/16-thumb.webp", now));

            // Product 17: Smart Watches Sport Edition - 4 SKUs
            skuMedias.Add(CreateSkuMedia("SKU-ELEC-017-WATCH", "image", "uploads/products/electronics/17.webp", "uploads/products/electronics/17-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-ELEC-017-WATCH-GOLD", "image", "uploads/products/electronics/17.webp", "uploads/products/electronics/17-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-ELEC-017-WATCH-SILVER", "image", "uploads/products/electronics/17.webp", "uploads/products/electronics/17-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-ELEC-017-WATCH-PRO", "image", "uploads/products/electronics/17.webp", "uploads/products/electronics/17-thumb.webp", now));

            // Product 18: iPhone 12 Pro Max - 4 SKUs
            skuMedias.Add(CreateSkuMedia("SKU-ELEC-018-IP12PM-SLV", "image", "uploads/products/electronics/18.webp", "uploads/products/electronics/18-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-ELEC-018-IP12PM-GLD", "image", "uploads/products/electronics/18.webp", "uploads/products/electronics/18-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-ELEC-018-IP12PM-GRY", "image", "uploads/products/electronics/18.webp", "uploads/products/electronics/18-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-ELEC-018-IP12PM-256GB", "image", "uploads/products/electronics/18.webp", "uploads/products/electronics/18-thumb.webp", now));

            // Product 19: iPhone 13 Pro Max Gold - 4 SKUs
            skuMedias.Add(CreateSkuMedia("SKU-ELEC-019-IP13PM-GLD-512", "image", "uploads/products/electronics/19.webp", "uploads/products/electronics/19-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-ELEC-019-IP13PM-ROS", "image", "uploads/products/electronics/19.webp", "uploads/products/electronics/19-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-ELEC-019-IP13PM-BLU", "image", "uploads/products/electronics/19.webp", "uploads/products/electronics/19-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-ELEC-019-IP13PM-GLD-256", "image", "uploads/products/electronics/19.webp", "uploads/products/electronics/19-thumb.webp", now));

            // Product 20: HTC VIVE Pro 2 VR Headset - 4 SKUs
            skuMedias.Add(CreateSkuMedia("SKU-ELEC-020-VR", "image", "uploads/products/electronics/20.webp", "uploads/products/electronics/20-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-ELEC-020-VR-FOCUS", "image", "uploads/products/electronics/20.webp", "uploads/products/electronics/20-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-ELEC-020-VR-COSMOS", "image", "uploads/products/electronics/20.webp", "uploads/products/electronics/20-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-ELEC-020-VR-PRO-BUNDLE", "image", "uploads/products/electronics/20.webp", "uploads/products/electronics/20-thumb.webp", now));

            // Product 21: Samsung Odyssey G9 Gaming Monitor - 4 SKUs
            skuMedias.Add(CreateSkuMedia("SKU-ELEC-021-MON", "image", "uploads/products/electronics/21.webp", "uploads/products/electronics/21-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-ELEC-021-MON-34", "image", "uploads/products/electronics/21.webp", "uploads/products/electronics/21-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-ELEC-021-MON-27", "image", "uploads/products/electronics/21.webp", "uploads/products/electronics/21-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-ELEC-021-MON-32", "image", "uploads/products/electronics/21.webp", "uploads/products/electronics/21-thumb.webp", now));

            // Product 22: HiPad Max Tablet - 4 SKUs
            skuMedias.Add(CreateSkuMedia("SKU-ELEC-022-TAB", "image", "uploads/products/electronics/22.webp", "uploads/products/electronics/22-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-ELEC-022-TAB-128", "image", "uploads/products/electronics/22.webp", "uploads/products/electronics/22-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-ELEC-022-TAB-512", "image", "uploads/products/electronics/22.webp", "uploads/products/electronics/22-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-ELEC-022-TAB-PRO", "image", "uploads/products/electronics/22.webp", "uploads/products/electronics/22-thumb.webp", now));

            // Product 23: Quadcopter UAV Drone - 4 SKUs
            skuMedias.Add(CreateSkuMedia("SKU-ELEC-023-DRONE", "image", "uploads/products/electronics/23.webp", "uploads/products/electronics/23-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-ELEC-023-DRONE-8K", "image", "uploads/products/electronics/23.webp", "uploads/products/electronics/23-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-ELEC-023-DRONE-BASIC", "image", "uploads/products/electronics/23.webp", "uploads/products/electronics/23-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-ELEC-023-DRONE-STUDIO", "image", "uploads/products/electronics/23.webp", "uploads/products/electronics/23-thumb.webp", now));

            // Product 24: Acer GVB708 Laptop - 4 SKUs
            skuMedias.Add(CreateSkuMedia("SKU-ELEC-024-LAPTOP", "image", "uploads/products/electronics/24.webp", "uploads/products/electronics/24-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-ELEC-024-LAPTOP-BK", "image", "uploads/products/electronics/24.webp", "uploads/products/electronics/24-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-ELEC-024-LAPTOP-32GB", "image", "uploads/products/electronics/24.webp", "uploads/products/electronics/24-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-ELEC-024-LAPTOP-4K", "image", "uploads/products/electronics/24.webp", "uploads/products/electronics/24-thumb.webp", now));

            // ==================== FOOD & BEVERAGES MEDIA (SKU mapping) ====================

            // Product 25: Egoiste Arabica Coffee - 4 SKUs
            skuMedias.Add(CreateSkuMedia("SKU-FOOD-001-1KG", "image", "uploads/products/food/1.webp", "uploads/products/food/1-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-FOOD-001-500G", "image", "uploads/products/food/1.webp", "uploads/products/food/1-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-FOOD-001-DARK", "image", "uploads/products/food/1.webp", "uploads/products/food/1-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-FOOD-001-LIGHT", "image", "uploads/products/food/1.webp", "uploads/products/food/1-thumb.webp", now));

            // Product 26: Coca Cola - 4 SKUs
            skuMedias.Add(CreateSkuMedia("SKU-FOOD-002-24PK", "image", "uploads/products/food/2.webp", "uploads/products/food/2-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-FOOD-002-12PK", "image", "uploads/products/food/2.webp", "uploads/products/food/2-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-FOOD-002-ZERO", "image", "uploads/products/food/2.webp", "uploads/products/food/2-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-FOOD-002-CHERRY", "image", "uploads/products/food/2.webp", "uploads/products/food/2-thumb.webp", now));

            // Product 27: Spry Chewing Gum - 4 SKUs
            skuMedias.Add(CreateSkuMedia("SKU-FOOD-003-100PK", "image", "uploads/products/food/3.webp", "uploads/products/food/3-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-FOOD-003-50PK", "image", "uploads/products/food/3.webp", "uploads/products/food/3-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-FOOD-003-CINNAMON", "image", "uploads/products/food/3.webp", "uploads/products/food/3-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-FOOD-003-SPEARMINT", "image", "uploads/products/food/3.webp", "uploads/products/food/3-thumb.webp", now));

            // Product 28: Monster Energy - 4 SKUs
            skuMedias.Add(CreateSkuMedia("SKU-FOOD-004-12PK", "image", "uploads/products/food/4.webp", "uploads/products/food/4-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-FOOD-004-ORIGINAL", "image", "uploads/products/food/4.webp", "uploads/products/food/4-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-FOOD-004-ULTRA", "image", "uploads/products/food/4.webp", "uploads/products/food/4-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-FOOD-004-IMPORT", "image", "uploads/products/food/4.webp", "uploads/products/food/4-thumb.webp", now));

            // Product 29: Evian Mineral Water - 4 SKUs
            skuMedias.Add(CreateSkuMedia("SKU-FOOD-005-24PK", "image", "uploads/products/food/5.webp", "uploads/products/food/5-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-FOOD-005-1L", "image", "uploads/products/food/5.webp", "uploads/products/food/5-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-FOOD-005-1.5L", "image", "uploads/products/food/5.webp", "uploads/products/food/5-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-FOOD-005-12PK-1L", "image", "uploads/products/food/5.webp", "uploads/products/food/5-thumb.webp", now));

            // Product 30: Schweppes Lemon - 4 SKUs
            skuMedias.Add(CreateSkuMedia("SKU-FOOD-006-24PK", "image", "uploads/products/food/6.webp", "uploads/products/food/6-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-FOOD-006-TONIC", "image", "uploads/products/food/6.webp", "uploads/products/food/6-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-FOOD-006-GINGER", "image", "uploads/products/food/6.webp", "uploads/products/food/6-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-FOOD-006-MIX", "image", "uploads/products/food/6.webp", "uploads/products/food/6-thumb.webp", now));

            // Product 31: Dolce Gusto Cappuccino - 4 SKUs
            skuMedias.Add(CreateSkuMedia("SKU-FOOD-007-16PK", "image", "uploads/products/food/7.webp", "uploads/products/food/7-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-FOOD-007-LATTE", "image", "uploads/products/food/7.webp", "uploads/products/food/7-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-FOOD-007-ESPRESSO", "image", "uploads/products/food/7.webp", "uploads/products/food/7-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-FOOD-007-BUNDLE", "image", "uploads/products/food/7.webp", "uploads/products/food/7-thumb.webp", now));

            // Product 32: BeGood Foods Black Quinoa - 4 SKUs
            skuMedias.Add(CreateSkuMedia("SKU-FOOD-008-500G", "image", "uploads/products/food/8.webp", "uploads/products/food/8-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-FOOD-008-1KG", "image", "uploads/products/food/8.webp", "uploads/products/food/8-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-FOOD-008-WHITE", "image", "uploads/products/food/8.webp", "uploads/products/food/8-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-FOOD-008-MIX", "image", "uploads/products/food/8.webp", "uploads/products/food/8-thumb.webp", now));

            // Product 33: Nordic Oats Gluten Free - 4 SKUs
            skuMedias.Add(CreateSkuMedia("SKU-FOOD-009-1KG", "image", "uploads/products/food/9.webp", "uploads/products/food/9-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-FOOD-009-500G", "image", "uploads/products/food/9.webp", "uploads/products/food/9-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-FOOD-009-ORGANIC", "image", "uploads/products/food/9.webp", "uploads/products/food/9-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-FOOD-009-2KG", "image", "uploads/products/food/9.webp", "uploads/products/food/9-thumb.webp", now));

            // Product 34: Jacobs Milka Instant Coffee - 4 SKUs
            skuMedias.Add(CreateSkuMedia("SKU-FOOD-010-500G", "image", "uploads/products/food/10.webp", "uploads/products/food/10-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-FOOD-010-CAPPUCCINO", "image", "uploads/products/food/10.webp", "uploads/products/food/10-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-FOOD-010-CLASSIC", "image", "uploads/products/food/10.webp", "uploads/products/food/10-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-FOOD-010-LATTE", "image", "uploads/products/food/10.webp", "uploads/products/food/10-thumb.webp", now));

            // Product 35: Goodwill Sanca Olive Oil - 4 SKUs
            skuMedias.Add(CreateSkuMedia("SKU-FOOD-011-5L", "image", "uploads/products/food/11.webp", "uploads/products/food/11-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-FOOD-011-1L", "image", "uploads/products/food/11.webp", "uploads/products/food/11-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-FOOD-011-500ML", "image", "uploads/products/food/11.webp", "uploads/products/food/11-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-FOOD-011-3L", "image", "uploads/products/food/11.webp", "uploads/products/food/11-thumb.webp", now));

            // Product 36: Pergale Picks Strawberry Jam - 4 SKUs
            skuMedias.Add(CreateSkuMedia("SKU-FOOD-012-1KG", "image", "uploads/products/food/12.webp", "uploads/products/food/12-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-FOOD-012-400G", "image", "uploads/products/food/12.webp", "uploads/products/food/12-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-FOOD-012-RASPBERRY", "image", "uploads/products/food/12.webp", "uploads/products/food/12-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-FOOD-012-BLUEBERRY", "image", "uploads/products/food/12.webp", "uploads/products/food/12-thumb.webp", now));

            // Product 37: Skittles Fruitty Candy - 4 SKUs
            skuMedias.Add(CreateSkuMedia("SKU-FOOD-013-FAMILY", "image", "uploads/products/food/13.webp", "uploads/products/food/13-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-FOOD-013-SINGLE", "image", "uploads/products/food/13.webp", "uploads/products/food/13-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-FOOD-013-TROPICAL", "image", "uploads/products/food/13.webp", "uploads/products/food/13-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-FOOD-013-WILDBERRY", "image", "uploads/products/food/13.webp", "uploads/products/food/13-thumb.webp", now));

            // Product 38: Jelly Bean Assortment - 4 SKUs
            skuMedias.Add(CreateSkuMedia("SKU-FOOD-014-CUP", "image", "uploads/products/food/14.webp", "uploads/products/food/14-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-FOOD-014-BULK", "image", "uploads/products/food/14.webp", "uploads/products/food/14-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-FOOD-014-SOUR", "image", "uploads/products/food/14.webp", "uploads/products/food/14-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-FOOD-014-TROPICAL", "image", "uploads/products/food/14.webp", "uploads/products/food/14-thumb.webp", now));

            // Product 39: M&M Peanut Chocolate - 4 SKUs
            skuMedias.Add(CreateSkuMedia("SKU-FOOD-015-1KG", "image", "uploads/products/food/15.webp", "uploads/products/food/15-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-FOOD-015-PLAIN", "image", "uploads/products/food/15.webp", "uploads/products/food/15-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-FOOD-015-CRISPY", "image", "uploads/products/food/15.webp", "uploads/products/food/15-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-FOOD-015-500G", "image", "uploads/products/food/15.webp", "uploads/products/food/15-thumb.webp", now));

            // Product 40: Guylian Seashells - 4 SKUs
            skuMedias.Add(CreateSkuMedia("SKU-FOOD-016-BOX", "image", "uploads/products/food/16.webp", "uploads/products/food/16-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-FOOD-016-DOUBLE", "image", "uploads/products/food/16.webp", "uploads/products/food/16-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-FOOD-016-DARK", "image", "uploads/products/food/16.webp", "uploads/products/food/16-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-FOOD-016-ASSORTED", "image", "uploads/products/food/16.webp", "uploads/products/food/16-thumb.webp", now));

            // Product 41: Chocolat de Napoleon Truffles - 4 SKUs
            skuMedias.Add(CreateSkuMedia("SKU-FOOD-017-BOX", "image", "uploads/products/food/17.webp", "uploads/products/food/17-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-FOOD-017-24PC", "image", "uploads/products/food/17.webp", "uploads/products/food/17-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-FOOD-017-DARK", "image", "uploads/products/food/17.webp", "uploads/products/food/17-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-FOOD-017-SUPREME", "image", "uploads/products/food/17.webp", "uploads/products/food/17-thumb.webp", now));

            // Product 42: Ferrero Rocher - 4 SKUs
            skuMedias.Add(CreateSkuMedia("SKU-FOOD-018-16PK", "image", "uploads/products/food/18.webp", "uploads/products/food/18-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-FOOD-018-24PK", "image", "uploads/products/food/18.webp", "uploads/products/food/18-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-FOOD-018-DARK", "image", "uploads/products/food/18.webp", "uploads/products/food/18-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-FOOD-018-BOX", "image", "uploads/products/food/18.webp", "uploads/products/food/18-thumb.webp", now));

            // ==================== FASHION MEDIA (SKU mapping) ====================

            // Product 43: Levis Issue Backpack - 4 SKUs
            skuMedias.Add(CreateSkuMedia("SKU-FASH-001-BK", "image", "uploads/products/fashion/1.webp", "uploads/products/fashion/1-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-FASH-001-NAVY", "image", "uploads/products/fashion/1.webp", "uploads/products/fashion/1-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-FASH-001-KHAKI", "image", "uploads/products/fashion/1.webp", "uploads/products/fashion/1-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-FASH-001-40L", "image", "uploads/products/fashion/1.webp", "uploads/products/fashion/1-thumb.webp", now));

            // Product 44: SNSY Fancy Woman Sandals - 4 SKUs
            skuMedias.Add(CreateSkuMedia("SKU-FASH-002-RD-36", "image", "uploads/products/fashion/2.webp", "uploads/products/fashion/2-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-FASH-002-RD-38", "image", "uploads/products/fashion/2.webp", "uploads/products/fashion/2-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-FASH-002-RD-40", "image", "uploads/products/fashion/2.webp", "uploads/products/fashion/2-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-FASH-002-BK", "image", "uploads/products/fashion/2.webp", "uploads/products/fashion/2-thumb.webp", now));

            // Product 45: Levis Classic Red Hoodie - 4 SKUs
            skuMedias.Add(CreateSkuMedia("SKU-FASH-003-RD-S", "image", "uploads/products/fashion/3.webp", "uploads/products/fashion/3-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-FASH-003-RD-M", "image", "uploads/products/fashion/3.webp", "uploads/products/fashion/3-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-FASH-003-RD-L", "image", "uploads/products/fashion/3.webp", "uploads/products/fashion/3-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-FASH-003-BLK", "image", "uploads/products/fashion/3.webp", "uploads/products/fashion/3-thumb.webp", now));

            // Product 46: Traum Signature Graffiti Hat - 4 SKUs
            skuMedias.Add(CreateSkuMedia("SKU-FASH-004-GRF-BK", "image", "uploads/products/fashion/4.webp", "uploads/products/fashion/4-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-FASH-004-GRF-WHI", "image", "uploads/products/fashion/4.webp", "uploads/products/fashion/4-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-FASH-004-GRF-RED", "image", "uploads/products/fashion/4.webp", "uploads/products/fashion/4-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-FASH-004-CLASSIC", "image", "uploads/products/fashion/4.webp", "uploads/products/fashion/4-thumb.webp", now));

            // Product 47: Traum Yellow Umbrella - 4 SKUs
            skuMedias.Add(CreateSkuMedia("SKU-FASH-005-YL", "image", "uploads/products/fashion/5.webp", "uploads/products/fashion/5-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-FASH-005-BL", "image", "uploads/products/fashion/5.webp", "uploads/products/fashion/5-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-FASH-005-RED", "image", "uploads/products/fashion/5.webp", "uploads/products/fashion/5-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-FASH-005-AUTO", "image", "uploads/products/fashion/5.webp", "uploads/products/fashion/5-thumb.webp", now));

            // Product 48: Puma Ocean Colors Backpack - 4 SKUs
            skuMedias.Add(CreateSkuMedia("SKU-FASH-006-OC", "image", "uploads/products/fashion/6.webp", "uploads/products/fashion/6-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-FASH-006-BK", "image", "uploads/products/fashion/6.webp", "uploads/products/fashion/6-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-FASH-006-GR", "image", "uploads/products/fashion/6.webp", "uploads/products/fashion/6-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-FASH-006-LARGE", "image", "uploads/products/fashion/6.webp", "uploads/products/fashion/6-thumb.webp", now));

            // Product 49: Classic Black Sneakers - 4 SKUs
            skuMedias.Add(CreateSkuMedia("SKU-FASH-007-BK-38", "image", "uploads/products/fashion/7.webp", "uploads/products/fashion/7-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-FASH-007-BK-42", "image", "uploads/products/fashion/7.webp", "uploads/products/fashion/7-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-FASH-007-WH", "image", "uploads/products/fashion/7.webp", "uploads/products/fashion/7-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-FASH-007-NAVY", "image", "uploads/products/fashion/7.webp", "uploads/products/fashion/7-thumb.webp", now));

            // Product 50: Crocs Unicorn Dreams - 4 SKUs
            skuMedias.Add(CreateSkuMedia("SKU-FASH-008-UNI-35", "image", "uploads/products/fashion/8.webp", "uploads/products/fashion/8-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-FASH-008-UNI-38", "image", "uploads/products/fashion/8.webp", "uploads/products/fashion/8-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-FASH-008-UNI-41", "image", "uploads/products/fashion/8.webp", "uploads/products/fashion/8-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-FASH-008-FLAMINGO", "image", "uploads/products/fashion/8.webp", "uploads/products/fashion/8-thumb.webp", now));

            // Product 51: Puma Crossbody Bag - 4 SKUs
            skuMedias.Add(CreateSkuMedia("SKU-FASH-009-BK", "image", "uploads/products/fashion/9.webp", "uploads/products/fashion/9-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-FASH-009-RED", "image", "uploads/products/fashion/9.webp", "uploads/products/fashion/9-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-FASH-009-NAVY", "image", "uploads/products/fashion/9.webp", "uploads/products/fashion/9-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-FASH-009-MEDIUM", "image", "uploads/products/fashion/9.webp", "uploads/products/fashion/9-thumb.webp", now));

            // Product 52: Yumi Sunny Yellow Backpack - 4 SKUs
            skuMedias.Add(CreateSkuMedia("SKU-FASH-010-YL", "image", "uploads/products/fashion/10.webp", "uploads/products/fashion/10-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-FASH-010-PINK", "image", "uploads/products/fashion/10.webp", "uploads/products/fashion/10-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-FASH-010-MINT", "image", "uploads/products/fashion/10.webp", "uploads/products/fashion/10-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-FASH-010-LARGE", "image", "uploads/products/fashion/10.webp", "uploads/products/fashion/10-thumb.webp", now));

            // Product 53: Guess Black Leather Bag - 4 SKUs
            skuMedias.Add(CreateSkuMedia("SKU-FASH-011-BK", "image", "uploads/products/fashion/11.webp", "uploads/products/fashion/11-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-FASH-011-BROWN", "image", "uploads/products/fashion/11.webp", "uploads/products/fashion/11-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-FASH-011-BEIGE", "image", "uploads/products/fashion/11.webp", "uploads/products/fashion/11-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-FASH-011-RED", "image", "uploads/products/fashion/11.webp", "uploads/products/fashion/11-thumb.webp", now));

            // Product 54: Parfois Woman Flower Backpack - 4 SKUs
            skuMedias.Add(CreateSkuMedia("SKU-FASH-012-FLR", "image", "uploads/products/fashion/12.webp", "uploads/products/fashion/12-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-FASH-012-ROSE", "image", "uploads/products/fashion/12.webp", "uploads/products/fashion/12-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-FASH-012-SUNFLOWER", "image", "uploads/products/fashion/12.webp", "uploads/products/fashion/12-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-FASH-012-VINTAGE", "image", "uploads/products/fashion/12.webp", "uploads/products/fashion/12-thumb.webp", now));

            // ==================== SERVICES MEDIA (SKU mapping) ====================

            // Product 55: UPS Express Shipping - 4 SKUs
            skuMedias.Add(CreateSkuMedia("SKU-SERV-001-EXP", "image", "uploads/products/services/1.webp", "uploads/products/services/1-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-SERV-001-STANDARD", "image", "uploads/products/services/1.webp", "uploads/products/services/1-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-SERV-001-OVERNIGHT", "image", "uploads/products/services/1.webp", "uploads/products/services/1-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-SERV-001-INTL", "image", "uploads/products/services/1.webp", "uploads/products/services/1-thumb.webp", now));

            // Product 56: Gift Cards Loyalty Program - 4 SKUs
            skuMedias.Add(CreateSkuMedia("SKU-SERV-002-25", "image", "uploads/products/services/2.webp", "uploads/products/services/2-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-SERV-002-50", "image", "uploads/products/services/2.webp", "uploads/products/services/2-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-SERV-002-100", "image", "uploads/products/services/2.webp", "uploads/products/services/2-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-SERV-002-200", "image", "uploads/products/services/2.webp", "uploads/products/services/2-thumb.webp", now));

            // Product 57: Sustainable Packaging Service - 4 SKUs
            skuMedias.Add(CreateSkuMedia("SKU-SERV-003-PKG", "image", "uploads/products/services/3.webp", "uploads/products/services/3-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-SERV-003-PREMIUM", "image", "uploads/products/services/3.webp", "uploads/products/services/3-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-SERV-003-BUSINESS", "image", "uploads/products/services/3.webp", "uploads/products/services/3-thumb.webp", now));
            skuMedias.Add(CreateSkuMedia("SKU-SERV-003-DELUXE", "image", "uploads/products/services/3.webp", "uploads/products/services/3-thumb.webp", now));

            // Add all to context
            await context.SkuMedias.AddRangeAsync(skuMedias);
            await context.SaveChangesAsync();
        }

        private static SkuMedia CreateSkuMedia(string skuNo, string mediaType, string url, string? thumbnailUrl, DateTime now)
        {
            return new SkuMedia
            {
                SkuNo = skuNo,
                MediaType = mediaType,
                Url = url,
                ThumbnailUrl = thumbnailUrl,
                CreatedAt = now,
                UpdatedAt = now
            };
        }
    }
}
