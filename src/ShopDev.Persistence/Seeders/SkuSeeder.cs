using ShopDev.Domain.Entities;
using System.Text.Json;

namespace ShopDev.Persistence.Seeders
{
    /// <summary>
    /// Seeds Sku, SkuAttr, and SkuSpec data for products
    /// </summary>
    public static class SkuSeeder
    {
        public static async Task SeedSkuDataAsync(AppDbContext context)
        {
            // Check if SKUs already exist
            if (context.Skus.Any())
                return;

            var now = DateTime.UtcNow;
            var skus = new List<Sku>();
            var skuAttrs = new List<SkuAttr>();
            var skuSpecs = new List<SkuSpec>();

            long skuId = 1;

            // ==================== ELECTRONICS SKUS (Product IDs 1-24) ====================

            // Product 1: Oculus Quest 2 VR Headset 64 GB
            // Product 1: Oculus Quest 2 VR Headset - 4 SKUs
            skus.Add(CreateSku(skuId, "SKU-ELEC-001-BK64", "Oculus Quest 2 VR Headset 64GB Black",
                "VR Headset with 64GB storage", 1, "piece", 299.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-ELEC-001-BK64",
                new
                {
                    color = "Black",
                    storage = "64GB",
                    weight = "503g"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-001-BK64", "Color", "Black", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-001-BK64", "Storage", "64GB", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-001-BK64", "Weight", "503g", 3, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-ELEC-001-BK128", "Oculus Quest 2 VR Headset 128GB Black",
                "VR Headset with 128GB storage", 1, "piece", 349.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-ELEC-001-BK128",
                new
                {
                    color = "Black",
                    storage = "128GB",
                    weight = "503g"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-001-BK128", "Color", "Black", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-001-BK128", "Storage", "128GB", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-001-BK128", "Weight", "503g", 3, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-ELEC-001-WH64", "Oculus Quest 2 VR Headset 64GB White",
                "VR Headset with 64GB storage - White", 1, "piece", 299.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-ELEC-001-WH64",
                new
                {
                    color = "White",
                    storage = "64GB",
                    weight = "503g"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-001-WH64", "Color", "White", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-001-WH64", "Storage", "64GB", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-001-WH64", "Weight", "503g", 3, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-ELEC-001-WH128", "Oculus Quest 2 VR Headset 128GB White",
                "VR Headset with 128GB storage - White", 1, "piece", 349.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-ELEC-001-WH128",
                new
                {
                    color = "White",
                    storage = "128GB",
                    weight = "503g"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-001-WH128", "Color", "White", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-001-WH128", "Storage", "128GB", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-001-WH128", "Weight", "503g", 3, now));
            skuId++;


            // Product 2: Nintendo Switch Gaming Console
            skus.Add(CreateSku(skuId, "SKU-ELEC-002-GR", "Nintendo Switch Gaming Console Gray",
                "Hybrid gaming console", 1, "piece", 299.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-ELEC-002-GR",
                new
                {
                    color = "Gray",
                    processor = "NVIDIA Tegra",
                    ram = "4GB"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-002-GR", "Color", "Gray", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-002-GR", "Processor", "NVIDIA Tegra", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-002-GR", "RAM", "4GB", 3, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-ELEC-002-RD", "Nintendo Switch Gaming Console Red",
                "Hybrid gaming console - Red", 1, "piece", 299.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-ELEC-002-RD",
                new
                {
                    color = "Red",
                    processor = "NVIDIA Tegra",
                    ram = "4GB"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-002-RD", "Color", "Red", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-002-RD", "Processor", "NVIDIA Tegra", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-002-RD", "RAM", "4GB", 3, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-ELEC-002-BL", "Nintendo Switch Gaming Console Blue",
                "Hybrid gaming console - Blue", 1, "piece", 299.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-ELEC-002-BL",
                new
                {
                    color = "Blue",
                    processor = "NVIDIA Tegra",
                    ram = "4GB"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-002-BL", "Color", "Blue", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-002-BL", "Processor", "NVIDIA Tegra", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-002-BL", "RAM", "4GB", 3, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-ELEC-002-YL", "Nintendo Switch Gaming Console Yellow",
                "Hybrid gaming console - Yellow", 1, "piece", 299.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-ELEC-002-YL",
                new
                {
                    color = "Yellow",
                    processor = "NVIDIA Tegra",
                    ram = "4GB"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-002-YL", "Color", "Yellow", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-002-YL", "Processor", "NVIDIA Tegra", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-002-YL", "RAM", "4GB", 3, now));
            skuId++;


            // Product 3: Xiaomi WiFI Repeater Pro
            skus.Add(CreateSku(skuId, "SKU-ELEC-003-WH", "Xiaomi WiFI Repeater Pro White",
                "WiFi range extender", 1, "piece", 49.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-ELEC-003-WH",
                new
                {
                    color = "White",
                    wifiStandard = "802.11ac",
                    coverage = "3000sqft"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-003-WH", "Color", "White", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-003-WH", "WiFi Standard", "802.11ac", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-003-WH", "Coverage", "3000sqft", 3, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-ELEC-003-BK", "Xiaomi WiFI Repeater Pro Black",
                "WiFi range extender - Black", 1, "piece", 49.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-ELEC-003-BK",
                new
                {
                    color = "Black",
                    wifiStandard = "802.11ac",
                    coverage = "3000sqft"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-003-BK", "Color", "Black", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-003-BK", "WiFi Standard", "802.11ac", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-003-BK", "Coverage", "3000sqft", 3, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-ELEC-003-GR", "Xiaomi WiFI Repeater Pro Gray",
                "WiFi range extender - Gray", 1, "piece", 49.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-ELEC-003-GR",
                new
                {
                    color = "Gray",
                    wifiStandard = "802.11ac",
                    coverage = "3000sqft"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-003-GR", "Color", "Gray", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-003-GR", "WiFi Standard", "802.11ac", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-003-GR", "Coverage", "3000sqft", 3, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-ELEC-003-PR", "Xiaomi WiFI Repeater Pro Purple",
                "WiFi range extender - Purple", 1, "piece", 49.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-ELEC-003-PR",
                new
                {
                    color = "Purple",
                    wifiStandard = "802.11ac",
                    coverage = "3000sqft"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-003-PR", "Color", "Purple", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-003-PR", "WiFi Standard", "802.11ac", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-003-PR", "Coverage", "3000sqft", 3, now));
            skuId++;


            // Product 4: AMD Ryzen 7 5700X Processor
            skus.Add(CreateSku(skuId, "SKU-ELEC-004-R7", "AMD Ryzen 7 5700X Processor 8-Core",
                 "High-performance processor", 1, "piece", 249.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-ELEC-004-R7",
                new
                {
                    cores = 8,
                    threads = 16,
                    baseClock = "3.6GHz",
                    socket = "AM4"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-004-R7", "Cores", "8", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-004-R7", "Threads", "16", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-004-R7", "Base Clock", "3.6GHz", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-004-R7", "Socket", "AM4", 4, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-ELEC-004-R9", "AMD Ryzen 9 5900X Processor 12-Core",
                "High-performance processor 12-core", 1, "piece", 379.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-ELEC-004-R9",
                new
                {
                    cores = 12,
                    threads = 24,
                    baseClock = "3.7GHz",
                    socket = "AM4"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-004-R9", "Cores", "12", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-004-R9", "Threads", "24", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-004-R9", "Base Clock", "3.7GHz", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-004-R9", "Socket", "AM4", 4, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-ELEC-004-R5", "AMD Ryzen 5 5600X Processor 6-Core",
                "High-performance processor 6-core", 1, "piece", 199.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-ELEC-004-R5",
                new
                {
                    cores = 6,
                    threads = 12,
                    baseClock = "3.7GHz",
                    socket = "AM4"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-004-R5", "Cores", "6", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-004-R5", "Threads", "12", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-004-R5", "Base Clock", "3.7GHz", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-004-R5", "Socket", "AM4", 4, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-ELEC-004-R7X", "AMD Ryzen 7 5800X Processor 8-Core",
                "High-performance processor with higher clock", 1, "piece", 299.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-ELEC-004-R7X",
                new
                {
                    cores = 8,
                    threads = 16,
                    baseClock = "3.8GHz",
                    socket = "AM4"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-004-R7X", "Cores", "8", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-004-R7X", "Threads", "16", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-004-R7X", "Base Clock", "3.8GHz", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-004-R7X", "Socket", "AM4", 4, now));
            skuId++;


            // Product 5: Aorus Radeon RX 6750 XT GPU
            skus.Add(CreateSku(skuId, "SKU-ELEC-005-GPU", "Aorus Radeon RX 6750 XT 12GB",
                 "Advanced graphics card", 1, "piece", 349.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-ELEC-005-GPU",
                new
                {
                    vram = "12GB",
                    interface_ = "PCIe 4.0",
                    cooling = "Triple-fan"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-005-GPU", "VRAM", "12GB", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-005-GPU", "Interface", "PCIe 4.0", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-005-GPU", "Cooling", "Triple-fan", 3, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-ELEC-005-RX6800", "Aorus Radeon RX 6800 XT 16GB",
                "Advanced graphics card 16GB", 1, "piece", 449.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-ELEC-005-RX6800",
                new
                {
                    vram = "16GB",
                    interface_ = "PCIe 4.0",
                    cooling = "Triple-fan"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-005-RX6800", "VRAM", "16GB", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-005-RX6800", "Interface", "PCIe 4.0", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-005-RX6800", "Cooling", "Triple-fan", 3, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-ELEC-005-RX6700", "Aorus Radeon RX 6700 XT 12GB",
                "Advanced graphics card entry level", 1, "piece", 299.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-ELEC-005-RX6700",
                new
                {
                    vram = "12GB",
                    interface_ = "PCIe 4.0",
                    cooling = "Dual-fan"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-005-RX6700", "VRAM", "12GB", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-005-RX6700", "Interface", "PCIe 4.0", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-005-RX6700", "Cooling", "Dual-fan", 3, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-ELEC-005-RX6900", "Aorus Radeon RX 6900 XT 16GB",
                "Advanced graphics card premium", 1, "piece", 549.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-ELEC-005-RX6900",
                new
                {
                    vram = "16GB",
                    interface_ = "PCIe 4.0",
                    cooling = "Triple-fan"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-005-RX6900", "VRAM", "16GB", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-005-RX6900", "Interface", "PCIe 4.0", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-005-RX6900", "Cooling", "Triple-fan", 3, now));
            skuId++;


            // Product 6: Xbox Series X Gaming Console
            skus.Add(CreateSku(skuId, "SKU-ELEC-006-XBOX", "Xbox Series X Gaming Console Black",
                 "Next-gen gaming console", 1, "piece", 499.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-ELEC-006-XBOX",
                new
                {
                    color = "Black",
                    storage = "1TB",
                    resolution = "4K@120Hz"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-006-XBOX", "Color", "Black", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-006-XBOX", "Storage", "1TB", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-006-XBOX", "Resolution", "4K@120Hz", 3, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-ELEC-006-XBOXS", "Xbox Series S Gaming Console White",
                "Next-gen gaming console entry model", 1, "piece", 299.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-ELEC-006-XBOXS",
                new
                {
                    color = "White",
                    storage = "512GB",
                    resolution = "1080p@60Hz"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-006-XBOXS", "Color", "White", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-006-XBOXS", "Storage", "512GB", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-006-XBOXS", "Resolution", "1080p@60Hz", 3, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-ELEC-006-XBOX2TB", "Xbox Series X Gaming Console 2TB Black",
                "Next-gen gaming console with extended storage", 1, "piece", 599.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-ELEC-006-XBOX2TB",
                new
                {
                    color = "Black",
                    storage = "2TB",
                    resolution = "4K@120Hz"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-006-XBOX2TB", "Color", "Black", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-006-XBOX2TB", "Storage", "2TB", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-006-XBOX2TB", "Resolution", "4K@120Hz", 3, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-ELEC-006-XBOXSU", "Xbox Series S Gaming Console Blue",
                "Next-gen gaming console entry model blue", 1, "piece", 299.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-ELEC-006-XBOXSU",
                new
                {
                    color = "Blue",
                    storage = "512GB",
                    resolution = "1080p@60Hz"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-006-XBOXSU", "Color", "Blue", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-006-XBOXSU", "Storage", "512GB", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-006-XBOXSU", "Resolution", "1080p@60Hz", 3, now));
            skuId++;


            // Product 7: Logi Wireless Keyboard
            skus.Add(CreateSku(skuId, "SKU-ELEC-007-KB", "Logi Wireless Keyboard Black",
                 "Ergonomic wireless keyboard", 1, "piece", 49.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-ELEC-007-KB",
                new
                {
                    color = "Black",
                    connectivity = "2.4GHz Wireless",
                    batteryLife = "36months"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-007-KB", "Color", "Black", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-007-KB", "Connectivity", "2.4GHz Wireless", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-007-KB", "Battery Life", "36 months", 3, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-ELEC-007-KBWH", "Logi Wireless Keyboard White",
                "Ergonomic wireless keyboard white", 1, "piece", 49.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-ELEC-007-KBWH",
                new
                {
                    color = "White",
                    connectivity = "2.4GHz Wireless",
                    batteryLife = "36months"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-007-KBWH", "Color", "White", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-007-KBWH", "Connectivity", "2.4GHz Wireless", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-007-KBWH", "Battery Life", "36 months", 3, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-ELEC-007-KBGR", "Logi Wireless Keyboard Gray",
                "Ergonomic wireless keyboard gray", 1, "piece", 49.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-ELEC-007-KBGR",
                new
                {
                    color = "Gray",
                    connectivity = "2.4GHz Wireless",
                    batteryLife = "36months"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-007-KBGR", "Color", "Gray", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-007-KBGR", "Connectivity", "2.4GHz Wireless", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-007-KBGR", "Battery Life", "36 months", 3, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-ELEC-007-KBSILVER", "Logi Wireless Keyboard Silver",
                "Ergonomic wireless keyboard silver", 1, "piece", 49.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-ELEC-007-KBSILVER",
                new
                {
                    color = "Silver",
                    connectivity = "2.4GHz Wireless",
                    batteryLife = "36months"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-007-KBSILVER", "Color", "Silver", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-007-KBSILVER", "Connectivity", "2.4GHz Wireless", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-007-KBSILVER", "Battery Life", "36 months", 3, now));
            skuId++;


            // Product 8: ARTLINE Overlord Gaming PC
            skus.Add(CreateSku(skuId, "SKU-ELEC-008-PC1", "ARTLINE Overlord Gaming PC RTX 3080",
                 "High-performance gaming PC", 1, "piece", 1299.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-ELEC-008-PC1",
                new
                {
                    gpu = "RTX 3080",
                    cpu = "i7-11700K",
                    ram = "32GB",
                    ssd = "1TB NVMe"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-008-PC1", "GPU", "RTX 3080", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-008-PC1", "CPU", "i7-11700K", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-008-PC1", "RAM", "32GB", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-008-PC1", "SSD", "1TB NVMe", 4, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-ELEC-008-PC1-2TB", "ARTLINE Overlord Gaming PC RTX 3080 2TB",
                "High-performance gaming PC extended storage", 1, "piece", 1399.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-ELEC-008-PC1-2TB",
                new
                {
                    gpu = "RTX 3080",
                    cpu = "i7-11700K",
                    ram = "32GB",
                    ssd = "2TB NVMe"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-008-PC1-2TB", "GPU", "RTX 3080", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-008-PC1-2TB", "CPU", "i7-11700K", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-008-PC1-2TB", "RAM", "32GB", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-008-PC1-2TB", "SSD", "2TB NVMe", 4, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-ELEC-008-PC1-64GB", "ARTLINE Overlord Gaming PC RTX 3080 64GB",
                "High-performance gaming PC with extra RAM", 1, "piece", 1499.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-ELEC-008-PC1-64GB",
                new
                {
                    gpu = "RTX 3080",
                    cpu = "i7-11700K",
                    ram = "64GB",
                    ssd = "2TB NVMe"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-008-PC1-64GB", "GPU", "RTX 3080", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-008-PC1-64GB", "CPU", "i7-11700K", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-008-PC1-64GB", "RAM", "64GB", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-008-PC1-64GB", "SSD", "2TB NVMe", 4, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-ELEC-008-PC1-3090", "ARTLINE Overlord Gaming PC RTX 3090",
                "High-performance gaming PC top tier", 1, "piece", 1699.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-ELEC-008-PC1-3090",
                new
                {
                    gpu = "RTX 3090",
                    cpu = "i9-11900K",
                    ram = "64GB",
                    ssd = "2TB NVMe"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-008-PC1-3090", "GPU", "RTX 3090", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-008-PC1-3090", "CPU", "i9-11900K", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-008-PC1-3090", "RAM", "64GB", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-008-PC1-3090", "SSD", "2TB NVMe", 4, now));
            skuId++;


            // Product 9: ARTLINE Samurai Gaming PC
            skus.Add(CreateSku(skuId, "SKU-ELEC-009-PC2", "ARTLINE Samurai Gaming PC RTX 3090",
                 "Premium gaming PC", 1, "piece", 1999.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-ELEC-009-PC2",
                new
                {
                    gpu = "RTX 3090",
                    cpu = "i9-11900K",
                    ram = "64GB",
                    ssd = "2TB NVMe"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-009-PC2", "GPU", "RTX 3090", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-009-PC2", "CPU", "i9-11900K", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-009-PC2", "RAM", "64GB", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-009-PC2", "SSD", "2TB NVMe", 4, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-ELEC-009-PC2-4TB", "ARTLINE Samurai Gaming PC RTX 3090 4TB",
                "Premium gaming PC with large storage", 1, "piece", 2099.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-ELEC-009-PC2-4TB",
                new
                {
                    gpu = "RTX 3090",
                    cpu = "i9-11900K",
                    ram = "64GB",
                    ssd = "4TB NVMe"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-009-PC2-4TB", "GPU", "RTX 3090", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-009-PC2-4TB", "CPU", "i9-11900K", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-009-PC2-4TB", "RAM", "64GB", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-009-PC2-4TB", "SSD", "4TB NVMe", 4, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-ELEC-009-PC2-128GB", "ARTLINE Samurai Gaming PC RTX 3090 128GB",
                "Premium gaming PC with maximum RAM", 1, "piece", 2199.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-ELEC-009-PC2-128GB",
                new
                {
                    gpu = "RTX 3090",
                    cpu = "i9-11900K",
                    ram = "128GB",
                    ssd = "4TB NVMe"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-009-PC2-128GB", "GPU", "RTX 3090", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-009-PC2-128GB", "CPU", "i9-11900K", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-009-PC2-128GB", "RAM", "128GB", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-009-PC2-128GB", "SSD", "4TB NVMe", 4, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-ELEC-009-PC2-TITAN", "ARTLINE Samurai Gaming PC RTX Titan Ada",
                "Premium gaming PC ultimate", 1, "piece", 2499.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-ELEC-009-PC2-TITAN",
                new
                {
                    gpu = "RTX Titan Ada",
                    cpu = "i9-13900K",
                    ram = "128GB",
                    ssd = "8TB NVMe"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-009-PC2-TITAN", "GPU", "RTX Titan Ada", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-009-PC2-TITAN", "CPU", "i9-13900K", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-009-PC2-TITAN", "RAM", "128GB", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-009-PC2-TITAN", "SSD", "8TB NVMe", 4, now));
            skuId++;


            // Product 10: PlayStation 5 Gaming Console
            skus.Add(CreateSku(skuId, "SKU-ELEC-010-PS5", "PlayStation 5 Gaming Console White",
                 "Latest gen PlayStation", 1, "piece", 499.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-ELEC-010-PS5",
                new
                {
                    color = "White",
                    storage = "825GB SSD",
                    resolution = "4K@120Hz"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-010-PS5", "Color", "White", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-010-PS5", "Storage", "825GB SSD", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-010-PS5", "Resolution", "4K@120Hz", 3, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-ELEC-010-PS5-BK", "PlayStation 5 Gaming Console Black",
                "Latest gen PlayStation black", 1, "piece", 499.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-ELEC-010-PS5-BK",
                new
                {
                    color = "Black",
                    storage = "825GB SSD",
                    resolution = "4K@120Hz"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-010-PS5-BK", "Color", "Black", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-010-PS5-BK", "Storage", "825GB SSD", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-010-PS5-BK", "Resolution", "4K@120Hz", 3, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-ELEC-010-PS5-DISC", "PlayStation 5 Gaming Console White Disc Edition",
                "Latest gen PlayStation with disc drive", 1, "piece", 549.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-ELEC-010-PS5-DISC",
                new
                {
                    color = "White",
                    storage = "825GB SSD",
                    driveType = "Disc Drive"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-010-PS5-DISC", "Color", "White", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-010-PS5-DISC", "Storage", "825GB SSD", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-010-PS5-DISC", "Drive Type", "Disc Drive", 3, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-ELEC-010-PS5PRO", "PlayStation 5 Gaming Console Pro",
                "Latest gen PlayStation enhanced model", 1, "piece", 749.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-ELEC-010-PS5PRO",
                new
                {
                    color = "Black",
                    storage = "2TB SSD",
                    resolution = "4K@120Hz",
                    model = "Pro"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-010-PS5PRO", "Color", "Black", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-010-PS5PRO", "Storage", "2TB SSD", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-010-PS5PRO", "Resolution", "4K@120Hz", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-010-PS5PRO", "Model", "Pro", 4, now));
            skuId++;


            // Product 11: SteamDeck Gaming Console
            skus.Add(CreateSku(skuId, "SKU-ELEC-011-SD", "SteamDeck Gaming Console 64GB",
                 "Portable gaming device", 1, "piece", 399.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-ELEC-011-SD",
                new
                {
                    screen = "7-inch",
                    storage = "64GB",
                    os = "SteamOS"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-011-SD", "Screen", "7-inch", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-011-SD", "Storage", "64GB", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-011-SD", "OS", "SteamOS", 3, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-ELEC-011-SD256", "SteamDeck Gaming Console 256GB",
                "Portable gaming device with more storage", 1, "piece", 549.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-ELEC-011-SD256",
                new
                {
                    screen = "7-inch",
                    storage = "256GB",
                    os = "SteamOS"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-011-SD256", "Screen", "7-inch", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-011-SD256", "Storage", "256GB", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-011-SD256", "OS", "SteamOS", 3, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-ELEC-011-SD512", "SteamDeck Gaming Console 512GB",
                "Portable gaming device premium", 1, "piece", 649.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-ELEC-011-SD512",
                new
                {
                    screen = "7-inch",
                    storage = "512GB",
                    os = "SteamOS"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-011-SD512", "Screen", "7-inch", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-011-SD512", "Storage", "512GB", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-011-SD512", "OS", "SteamOS", 3, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-ELEC-011-SD-OLED", "SteamDeck Gaming Console OLED 512GB",
                "Portable gaming device with OLED screen", 1, "piece", 749.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-ELEC-011-SD-OLED",
                new
                {
                    screen = "7.4-inch OLED",
                    storage = "512GB",
                    os = "SteamOS"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-011-SD-OLED", "Screen", "7.4-inch OLED", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-011-SD-OLED", "Storage", "512GB", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-011-SD-OLED", "OS", "SteamOS", 3, now));
            skuId++;


            // Product 12: A4 Naraka Gaming Pro Keyboard
            skus.Add(CreateSku(skuId, "SKU-ELEC-012-KBMECH", "A4 Naraka Gaming Pro Keyboard RGB",
               "RGB mechanical gaming keyboard", 1, "piece", 99.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-ELEC-012-KBMECH",
                new
                {
                    type = "Mechanical",
                    switches = "Cherry MX",
                    lighting = "RGB",
                    keys = "Programmable"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-012-KBMECH", "Type", "Mechanical", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-012-KBMECH", "Switches", "Cherry MX", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-012-KBMECH", "Lighting", "RGB", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-012-KBMECH", "Keys", "Programmable", 4, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-ELEC-012-KBMECH-BR", "A4 Naraka Gaming Pro Keyboard Brown",
                "RGB mechanical gaming keyboard brown switches", 1, "piece", 89.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-ELEC-012-KBMECH-BR",
                new
                {
                    type = "Mechanical",
                    switches = "Brown MX",
                    lighting = "RGB",
                    keys = "Programmable"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-012-KBMECH-BR", "Type", "Mechanical", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-012-KBMECH-BR", "Switches", "Brown MX", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-012-KBMECH-BR", "Lighting", "RGB", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-012-KBMECH-BR", "Keys", "Programmable", 4, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-ELEC-012-KBMECH-BL", "A4 Naraka Gaming Pro Keyboard Blue",
                "RGB mechanical gaming keyboard blue switches", 1, "piece", 89.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-ELEC-012-KBMECH-BL",
                new
                {
                    type = "Mechanical",
                    switches = "Blue MX",
                    lighting = "RGB",
                    keys = "Programmable"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-012-KBMECH-BL", "Type", "Mechanical", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-012-KBMECH-BL", "Switches", "Blue MX", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-012-KBMECH-BL", "Lighting", "RGB", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-012-KBMECH-BL", "Keys", "Programmable", 4, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-ELEC-012-KBMECH-RED", "A4 Naraka Gaming Pro Keyboard Red",
                "RGB mechanical gaming keyboard red switches", 1, "piece", 99.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-ELEC-012-KBMECH-RED",
                new
                {
                    type = "Mechanical",
                    switches = "Red MX",
                    lighting = "RGB",
                    keys = "Programmable"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-012-KBMECH-RED", "Type", "Mechanical", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-012-KBMECH-RED", "Switches", "Red MX", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-012-KBMECH-RED", "Lighting", "RGB", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-012-KBMECH-RED", "Keys", "Programmable", 4, now));
            skuId++;


            // Product 13: Triple Camera - Infrared Night Vision
            skus.Add(CreateSku(skuId, "SKU-ELEC-013-CAM", "Triple Camera Infrared Night Vision System",
                 "Security camera system", 1, "piece", 199.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-ELEC-013-CAM",
                new
                {
                    cameras = 3,
                    resolution = "1080p",
                    nightVision = "Infrared",
                    connectivity = "WiFi"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-013-CAM", "Cameras", "3", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-013-CAM", "Resolution", "1080p", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-013-CAM", "Night Vision", "Infrared", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-013-CAM", "Connectivity", "WiFi", 4, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-ELEC-013-CAM-4K", "Quad Camera 4K Night Vision System",
                "Security camera system 4K", 1, "piece", 299.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-ELEC-013-CAM-4K",
                new
                {
                    cameras = 4,
                    resolution = "4K",
                    nightVision = "Infrared",
                    connectivity = "WiFi"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-013-CAM-4K", "Cameras", "4", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-013-CAM-4K", "Resolution", "4K", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-013-CAM-4K", "Night Vision", "Infrared", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-013-CAM-4K", "Connectivity", "WiFi", 4, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-ELEC-013-CAM-8", "Eight Camera Security System 1080p",
                "Security camera system 8 cameras", 1, "piece", 399.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-ELEC-013-CAM-8",
                new
                {
                    cameras = 8,
                    resolution = "1080p",
                    nightVision = "Infrared",
                    connectivity = "WiFi"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-013-CAM-8", "Cameras", "8", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-013-CAM-8", "Resolution", "1080p", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-013-CAM-8", "Night Vision", "Infrared", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-013-CAM-8", "Connectivity", "WiFi", 4, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-ELEC-013-CAM-PRO", "Professional 6 Camera 4K Night Vision",
                "Professional security camera system", 1, "piece", 499.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-ELEC-013-CAM-PRO",
                new
                {
                    cameras = 6,
                    resolution = "4K",
                    nightVision = "Infrared",
                    connectivity = "WiFi"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-013-CAM-PRO", "Cameras", "6", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-013-CAM-PRO", "Resolution", "4K", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-013-CAM-PRO", "Night Vision", "Infrared", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-013-CAM-PRO", "Connectivity", "WiFi", 4, now));
            skuId++;

            // Product 14: iPhone 13 Pro Max - 4 SKUs (continued)
            // ✅ SKU 1: Gold - 512GB
            skus.Add(CreateSku(skuId, "SKU-ELEC-014-IP13PM-GLD", "iPhone 13 Pro Max 512GB Gold",
                "Premium smartphone gold variant", 1, "piece", 1099.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-ELEC-014-IP13PM-GLD",
                new
                {
                    color = "Gold",
                    storage = "512GB",
                    screen = "6.7-inch",
                    processor = "A15 Bionic"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-014-IP13PM-GLD", "Color", "Gold", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-014-IP13PM-GLD", "Storage", "512GB", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-014-IP13PM-GLD", "Screen", "6.7-inch", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-014-IP13PM-GLD", "Processor", "A15 Bionic", 4, now));
            skuId++;

            // ✅ SKU 2: Silver - 256GB
            skus.Add(CreateSku(skuId, "SKU-ELEC-014-IP13PM-SLV-256", "iPhone 13 Pro Max 256GB Silver",
                "Premium smartphone silver 256GB", 1, "piece", 999.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-ELEC-014-IP13PM-SLV-256",
                new
                {
                    color = "Silver",
                    storage = "256GB",
                    screen = "6.7-inch",
                    processor = "A15 Bionic"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-014-IP13PM-SLV-256", "Color", "Silver", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-014-IP13PM-SLV-256", "Storage", "256GB", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-014-IP13PM-SLV-256", "Screen", "6.7-inch", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-014-IP13PM-SLV-256", "Processor", "A15 Bionic", 4, now));
            skuId++;

            // ✅ SKU 3: Black - 512GB
            skus.Add(CreateSku(skuId, "SKU-ELEC-014-IP13PM-BK", "iPhone 13 Pro Max 512GB Black",
                "Premium smartphone black variant", 1, "piece", 1099.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-ELEC-014-IP13PM-BK",
                new
                {
                    color = "Black",
                    storage = "512GB",
                    screen = "6.7-inch",
                    processor = "A15 Bionic"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-014-IP13PM-BK", "Color", "Black", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-014-IP13PM-BK", "Storage", "512GB", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-014-IP13PM-BK", "Screen", "6.7-inch", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-014-IP13PM-BK", "Processor", "A15 Bionic", 4, now));
            skuId++;

            // ✅ SKU 4: Purple - 256GB
            skus.Add(CreateSku(skuId, "SKU-ELEC-014-IP13PM-PRP-256", "iPhone 13 Pro Max 256GB Purple",
                "Premium smartphone purple 256GB", 1, "piece", 999.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-ELEC-014-IP13PM-PRP-256",
                new
                {
                    color = "Purple",
                    storage = "256GB",
                    screen = "6.7-inch",
                    processor = "A15 Bionic"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-014-IP13PM-PRP-256", "Color", "Purple", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-014-IP13PM-PRP-256", "Storage", "256GB", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-014-IP13PM-PRP-256", "Screen", "6.7-inch", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-014-IP13PM-PRP-256", "Processor", "A15 Bionic", 4, now));
            skuId++;

            // Product 15: Reference Premiere Monitor Speakers - 4 SKUs
            skus.Add(CreateSku(skuId, "SKU-ELEC-015-SPKR", "Reference Premiere Monitor Speakers Pair",
                "Professional audio speakers", 1, "piece", 299.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-ELEC-015-SPKR",
                new
                {
                    type = "Studio Monitors",
                    power = "2x60W",
                    frequency = "50Hz-20kHz",
                    connectivity = "XLR"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-015-SPKR", "Type", "Studio Monitors", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-015-SPKR", "Power", "2x60W", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-015-SPKR", "Frequency", "50Hz-20kHz", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-015-SPKR", "Connectivity", "XLR", 4, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-ELEC-015-SPKR-HI", "Reference Premiere Monitor Speakers 120W Pair",
                "Professional audio speakers high power", 1, "piece", 399.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-ELEC-015-SPKR-HI",
                new
                {
                    type = "Studio Monitors",
                    power = "2x120W",
                    frequency = "40Hz-20kHz",
                    connectivity = "XLR"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-015-SPKR-HI", "Type", "Studio Monitors", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-015-SPKR-HI", "Power", "2x120W", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-015-SPKR-HI", "Frequency", "40Hz-20kHz", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-015-SPKR-HI", "Connectivity", "XLR", 4, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-ELEC-015-SPKR-BT", "Reference Premiere Bluetooth Speakers Pair",
                "Professional audio speakers with Bluetooth", 1, "piece", 349.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-ELEC-015-SPKR-BT",
                new
                {
                    type = "Studio Monitors",
                    power = "2x60W",
                    frequency = "50Hz-20kHz",
                    connectivity = "XLR, Bluetooth"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-015-SPKR-BT", "Type", "Studio Monitors", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-015-SPKR-BT", "Power", "2x60W", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-015-SPKR-BT", "Frequency", "50Hz-20kHz", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-015-SPKR-BT", "Connectivity", "XLR, Bluetooth", 4, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-ELEC-015-SPKR-PRO", "Reference Premiere Pro Studio Monitors 5.1",
                "Professional 5.1 surround audio system", 1, "piece", 599.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-ELEC-015-SPKR-PRO",
                new
                {
                    type = "Studio Monitors 5.1",
                    power = "2x150W",
                    frequency = "30Hz-20kHz",
                    connectivity = "XLR, RCA"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-015-SPKR-PRO", "Type", "Studio Monitors 5.1", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-015-SPKR-PRO", "Power", "2x150W", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-015-SPKR-PRO", "Frequency", "30Hz-20kHz", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-015-SPKR-PRO", "Connectivity", "XLR, RCA", 4, now));
            skuId++;

            // Product 16: ELITE LCD Liquid CPU Cooler - 4 SKUs
            skus.Add(CreateSku(skuId, "SKU-ELEC-016-COOL", "ELITE LCD Liquid CPU Cooler 280mm",
                "Advanced liquid cooling", 1, "piece", 129.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-ELEC-016-COOL",
                new
                {
                    type = "Liquid",
                    radiatorSize = "280mm",
                    pumped = "Included",
                    noise = "Low"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-016-COOL", "Type", "Liquid", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-016-COOL", "Radiator Size", "280mm", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-016-COOL", "Pump", "Included", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-016-COOL", "Noise", "Low", 4, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-ELEC-016-COOL-360", "ELITE LCD Liquid CPU Cooler 360mm",
                "Advanced liquid cooling large", 1, "piece", 159.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-ELEC-016-COOL-360",
                new
                {
                    type = "Liquid",
                    radiatorSize = "360mm",
                    pumped = "Included",
                    noise = "Low"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-016-COOL-360", "Type", "Liquid", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-016-COOL-360", "Radiator Size", "360mm", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-016-COOL-360", "Pump", "Included", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-016-COOL-360", "Noise", "Low", 4, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-ELEC-016-COOL-420", "ELITE LCD Liquid CPU Cooler 420mm",
                "Advanced liquid cooling extra large", 1, "piece", 189.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-ELEC-016-COOL-420",
                new
                {
                    type = "Liquid",
                    radiatorSize = "420mm",
                    pumped = "Included",
                    noise = "Low"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-016-COOL-420", "Type", "Liquid", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-016-COOL-420", "Radiator Size", "420mm", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-016-COOL-420", "Pump", "Included", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-016-COOL-420", "Noise", "Low", 4, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-ELEC-016-COOL-RGB", "ELITE LCD Liquid CPU Cooler 280mm RGB",
                "Advanced liquid cooling with RGB", 1, "piece", 149.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-ELEC-016-COOL-RGB",
                new
                {
                    type = "Liquid",
                    radiatorSize = "280mm",
                    pumped = "Included",
                    lighting = "RGB"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-016-COOL-RGB", "Type", "Liquid", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-016-COOL-RGB", "Radiator Size", "280mm", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-016-COOL-RGB", "Pump", "Included", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-016-COOL-RGB", "Lighting", "RGB", 4, now));
            skuId++;

            // Product 17: Smart Watches Sport Edition - 4 SKUs
            skus.Add(CreateSku(skuId, "SKU-ELEC-017-WATCH", "Smart Watch Sport Edition Black",
                "Fitness tracking smartwatch", 1, "piece", 199.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-ELEC-017-WATCH",
                new
                {
                    color = "Black",
                    screen = "1.4-inch AMOLED",
                    battery = "14 days",
                    features = "Heart rate, GPS, Water resistant"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-017-WATCH", "Color", "Black", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-017-WATCH", "Screen", "1.4-inch AMOLED", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-017-WATCH", "Battery", "14 days", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-017-WATCH", "Features", "Heart rate, GPS, Water resistant", 4, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-ELEC-017-WATCH-GOLD", "Smart Watch Sport Edition Gold",
                "Fitness tracking smartwatch gold", 1, "piece", 199.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-ELEC-017-WATCH-GOLD",
                new
                {
                    color = "Gold",
                    screen = "1.4-inch AMOLED",
                    battery = "14 days",
                    features = "Heart rate, GPS, Water resistant"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-017-WATCH-GOLD", "Color", "Gold", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-017-WATCH-GOLD", "Screen", "1.4-inch AMOLED", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-017-WATCH-GOLD", "Battery", "14 days", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-017-WATCH-GOLD", "Features", "Heart rate, GPS, Water resistant", 4, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-ELEC-017-WATCH-SILVER", "Smart Watch Sport Edition Silver",
                "Fitness tracking smartwatch silver", 1, "piece", 199.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-ELEC-017-WATCH-SILVER",
                new
                {
                    color = "Silver",
                    screen = "1.4-inch AMOLED",
                    battery = "14 days",
                    features = "Heart rate, GPS, Water resistant"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-017-WATCH-SILVER", "Color", "Silver", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-017-WATCH-SILVER", "Screen", "1.4-inch AMOLED", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-017-WATCH-SILVER", "Battery", "14 days", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-017-WATCH-SILVER", "Features", "Heart rate, GPS, Water resistant", 4, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-ELEC-017-WATCH-PRO", "Smart Watch Sport Edition Pro",
                "Fitness tracking smartwatch pro model", 1, "piece", 299.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-ELEC-017-WATCH-PRO",
                new
                {
                    color = "Black",
                    screen = "1.6-inch AMOLED",
                    battery = "21 days",
                    features = "Heart rate, GPS, Water resistant, SpO2, Temperature"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-017-WATCH-PRO", "Color", "Black", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-017-WATCH-PRO", "Screen", "1.6-inch AMOLED", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-017-WATCH-PRO", "Battery", "21 days", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-017-WATCH-PRO", "Features", "Heart rate, GPS, Water resistant, SpO2, Temperature", 4, now));
            skuId++;

            // Product 18: iPhone 12 Pro Max - 4 SKUs
            skus.Add(CreateSku(skuId, "SKU-ELEC-018-IP12PM-SLV", "iPhone 12 Pro Max 512GB Silver",
                "Previous gen premium smartphone", 1, "piece", 899.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-ELEC-018-IP12PM-SLV",
                new
                {
                    color = "Silver",
                    storage = "512GB",
                    screen = "6.7-inch",
                    processor = "A14 Bionic"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-018-IP12PM-SLV", "Color", "Silver", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-018-IP12PM-SLV", "Storage", "512GB", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-018-IP12PM-SLV", "Screen", "6.7-inch", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-018-IP12PM-SLV", "Processor", "A14 Bionic", 4, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-ELEC-018-IP12PM-GLD", "iPhone 12 Pro Max 512GB Gold",
                "Previous gen premium smartphone gold", 1, "piece", 899.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-ELEC-018-IP12PM-GLD",
                new
                {
                    color = "Gold",
                    storage = "512GB",
                    screen = "6.7-inch",
                    processor = "A14 Bionic"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-018-IP12PM-GLD", "Color", "Gold", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-018-IP12PM-GLD", "Storage", "512GB", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-018-IP12PM-GLD", "Screen", "6.7-inch", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-018-IP12PM-GLD", "Processor", "A14 Bionic", 4, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-ELEC-018-IP12PM-GRY", "iPhone 12 Pro Max 512GB Graphite",
                "Previous gen premium smartphone graphite", 1, "piece", 899.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-ELEC-018-IP12PM-GRY",
                new
                {
                    color = "Graphite",
                    storage = "512GB",
                    screen = "6.7-inch",
                    processor = "A14 Bionic"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-018-IP12PM-GRY", "Color", "Graphite", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-018-IP12PM-GRY", "Storage", "512GB", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-018-IP12PM-GRY", "Screen", "6.7-inch", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-018-IP12PM-GRY", "Processor", "A14 Bionic", 4, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-ELEC-018-IP12PM-256GB", "iPhone 12 Pro Max 256GB Silver",
                "Previous gen premium smartphone 256GB", 1, "piece", 799.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-ELEC-018-IP12PM-256GB",
                new
                {
                    color = "Silver",
                    storage = "256GB",
                    screen = "6.7-inch",
                    processor = "A14 Bionic"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-018-IP12PM-256GB", "Color", "Silver", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-018-IP12PM-256GB", "Storage", "256GB", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-018-IP12PM-256GB", "Screen", "6.7-inch", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-018-IP12PM-256GB", "Processor", "A14 Bionic", 4, now));
            skuId++;

            // Product 19: iPhone 13 Pro Max Gold - 4 SKUs (FIX: thêm variant identifier)
            skus.Add(CreateSku(skuId, "SKU-ELEC-019-IP13PM-GLD-512", "iPhone 13 Pro Max 512GB Gold Variant",
                "Premium smartphone gold variant", 1, "piece", 1099.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-ELEC-019-IP13PM-GLD-512",
                new
                {
                    color = "Gold",
                    storage = "512GB",
                    screen = "6.7-inch",
                    processor = "A15 Bionic"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-019-IP13PM-GLD-512", "Color", "Gold", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-019-IP13PM-GLD-512", "Storage", "512GB", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-019-IP13PM-GLD-512", "Screen", "6.7-inch", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-019-IP13PM-GLD-512", "Processor", "A15 Bionic", 4, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-ELEC-019-IP13PM-ROS", "iPhone 13 Pro Max 512GB Rose Gold",
                "Premium smartphone rose gold", 1, "piece", 1099.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-ELEC-019-IP13PM-ROS",
                new
                {
                    color = "Rose Gold",
                    storage = "512GB",
                    screen = "6.7-inch",
                    processor = "A15 Bionic"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-019-IP13PM-ROS", "Color", "Rose Gold", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-019-IP13PM-ROS", "Storage", "512GB", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-019-IP13PM-ROS", "Screen", "6.7-inch", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-019-IP13PM-ROS", "Processor", "A15 Bionic", 4, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-ELEC-019-IP13PM-BLU", "iPhone 13 Pro Max 512GB Sierra Blue",
                "Premium smartphone sierra blue", 1, "piece", 1099.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-ELEC-019-IP13PM-BLU",
                new
                {
                    color = "Sierra Blue",
                    storage = "512GB",
                    screen = "6.7-inch",
                    processor = "A15 Bionic"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-019-IP13PM-BLU", "Color", "Sierra Blue", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-019-IP13PM-BLU", "Storage", "512GB", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-019-IP13PM-BLU", "Screen", "6.7-inch", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-019-IP13PM-BLU", "Processor", "A15 Bionic", 4, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-ELEC-019-IP13PM-GLD-256", "iPhone 13 Pro Max 256GB Gold Variant",
                "Premium smartphone gold 256GB variant", 1, "piece", 999.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-ELEC-019-IP13PM-GLD-256",
                new
                {
                    color = "Gold",
                    storage = "256GB",
                    screen = "6.7-inch",
                    processor = "A15 Bionic"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-019-IP13PM-GLD-256", "Color", "Gold", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-019-IP13PM-GLD-256", "Storage", "256GB", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-019-IP13PM-GLD-256", "Screen", "6.7-inch", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-019-IP13PM-GLD-256", "Processor", "A15 Bionic", 4, now));
            skuId++;
            // Product 20: HTC VIVE Pro 2 VR Headset - 4 SKUs
            skus.Add(CreateSku(skuId, "SKU-ELEC-020-VR", "HTC VIVE Pro 2 VR Headset Professional",
                "Professional VR headset", 1, "piece", 1399.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-ELEC-020-VR",
                new
                {
                    resolution = "2448x2448",
                    fieldOfView = "120°",
                    refreshRate = "120Hz",
                    tracking = "Inside-out"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-020-VR", "Resolution", "2448x2448", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-020-VR", "Field of View", "120°", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-020-VR", "Refresh Rate", "120Hz", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-020-VR", "Tracking", "Inside-out", 4, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-ELEC-020-VR-FOCUS", "HTC VIVE Focus 3 VR Headset",
                "Enterprise VR headset", 1, "piece", 999.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-ELEC-020-VR-FOCUS",
                new
                {
                    resolution = "1920x1920",
                    fieldOfView = "98°",
                    refreshRate = "90Hz",
                    tracking = "Inside-out"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-020-VR-FOCUS", "Resolution", "1920x1920", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-020-VR-FOCUS", "Field of View", "98°", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-020-VR-FOCUS", "Refresh Rate", "90Hz", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-020-VR-FOCUS", "Tracking", "Inside-out", 4, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-ELEC-020-VR-COSMOS", "HTC VIVE Cosmos Elite VR Headset",
                "Premium VR headset with controllers", 1, "piece", 799.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-ELEC-020-VR-COSMOS",
                new
                {
                    resolution = "1440x1700",
                    fieldOfView = "110°",
                    refreshRate = "90Hz",
                    tracking = "Outside-in"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-020-VR-COSMOS", "Resolution", "1440x1700", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-020-VR-COSMOS", "Field of View", "110°", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-020-VR-COSMOS", "Refresh Rate", "90Hz", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-020-VR-COSMOS", "Tracking", "Outside-in", 4, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-ELEC-020-VR-PRO-BUNDLE", "HTC VIVE Pro 2 with Full Bundle",
                "Professional VR headset with accessories bundle", 1, "piece", 1899.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-ELEC-020-VR-PRO-BUNDLE",
                new
                {
                    resolution = "2448x2448",
                    fieldOfView = "120°",
                    refreshRate = "120Hz",
                    bundle = "Pro 2 + Controllers + Station"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-020-VR-PRO-BUNDLE", "Resolution", "2448x2448", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-020-VR-PRO-BUNDLE", "Field of View", "120°", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-020-VR-PRO-BUNDLE", "Refresh Rate", "120Hz", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-020-VR-PRO-BUNDLE", "Bundle", "Pro 2 + Controllers + Station", 4, now));
            skuId++;

            // Product 21: Samsung Odyssey G9 Gaming Monitor - 4 SKUs
            skus.Add(CreateSku(skuId, "SKU-ELEC-021-MON", "Samsung Odyssey G9 49-inch Gaming Monitor",
                "Ultra-wide curved gaming monitor", 1, "piece", 1199.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-ELEC-021-MON",
                new
                {
                    size = "49-inch",
                    resolution = "5120x1440",
                    curve = "1800R",
                    refreshRate = "240Hz"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-021-MON", "Size", "49-inch", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-021-MON", "Resolution", "5120x1440", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-021-MON", "Curve", "1800R", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-021-MON", "Refresh Rate", "240Hz", 4, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-ELEC-021-MON-34", "Samsung Odyssey G8 34-inch Gaming Monitor",
                "Ultra-wide curved gaming monitor compact", 1, "piece", 799.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-ELEC-021-MON-34",
                new
                {
                    size = "34-inch",
                    resolution = "3440x1440",
                    curve = "1900R",
                    refreshRate = "165Hz"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-021-MON-34", "Size", "34-inch", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-021-MON-34", "Resolution", "3440x1440", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-021-MON-34", "Curve", "1900R", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-021-MON-34", "Refresh Rate", "165Hz", 4, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-ELEC-021-MON-27", "Samsung Odyssey G7 27-inch Gaming Monitor",
                "Standard curved gaming monitor", 1, "piece", 399.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-ELEC-021-MON-27",
                new
                {
                    size = "27-inch",
                    resolution = "2560x1440",
                    curve = "1800R",
                    refreshRate = "240Hz"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-021-MON-27", "Size", "27-inch", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-021-MON-27", "Resolution", "2560x1440", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-021-MON-27", "Curve", "1800R", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-021-MON-27", "Refresh Rate", "240Hz", 4, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-ELEC-021-MON-32", "Samsung Odyssey G9 32-inch Gaming Monitor",
                "Ultra-wide curved gaming monitor 32inch", 1, "piece", 899.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-ELEC-021-MON-32",
                new
                {
                    size = "32-inch",
                    resolution = "3840x2160",
                    curve = "1800R",
                    refreshRate = "144Hz"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-021-MON-32", "Size", "32-inch", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-021-MON-32", "Resolution", "3840x2160", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-021-MON-32", "Curve", "1800R", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-021-MON-32", "Refresh Rate", "144Hz", 4, now));
            skuId++;

            // Product 22: HiPad Max Tablet - 4 SKUs
            skus.Add(CreateSku(skuId, "SKU-ELEC-022-TAB", "HiPad Max 10.36-inch Tablet",
                "Large screen tablet", 1, "piece", 599.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-ELEC-022-TAB",
                new
                {
                    screen = "10.36-inch IPS",
                    processor = "Snapdragon 888",
                    ram = "8GB",
                    storage = "256GB"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-022-TAB", "Screen", "10.36-inch IPS", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-022-TAB", "Processor", "Snapdragon 888", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-022-TAB", "RAM", "8GB", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-022-TAB", "Storage", "256GB", 4, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-ELEC-022-TAB-128", "HiPad Max 10.36-inch Tablet 128GB",
                "Large screen tablet entry storage", 1, "piece", 499.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-ELEC-022-TAB-128",
                new
                {
                    screen = "10.36-inch IPS",
                    processor = "Snapdragon 888",
                    ram = "6GB",
                    storage = "128GB"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-022-TAB-128", "Screen", "10.36-inch IPS", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-022-TAB-128", "Processor", "Snapdragon 888", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-022-TAB-128", "RAM", "6GB", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-022-TAB-128", "Storage", "128GB", 4, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-ELEC-022-TAB-512", "HiPad Max 10.36-inch Tablet 512GB",
                "Large screen tablet premium storage", 1, "piece", 699.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-ELEC-022-TAB-512",
                new
                {
                    screen = "10.36-inch IPS",
                    processor = "Snapdragon 888",
                    ram = "12GB",
                    storage = "512GB"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-022-TAB-512", "Screen", "10.36-inch IPS", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-022-TAB-512", "Processor", "Snapdragon 888", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-022-TAB-512", "RAM", "12GB", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-022-TAB-512", "Storage", "512GB", 4, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-ELEC-022-TAB-PRO", "HiPad Max Pro 12-inch Tablet",
                "Large screen tablet professional", 1, "piece", 799.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-ELEC-022-TAB-PRO",
                new
                {
                    screen = "12-inch OLED",
                    processor = "Snapdragon 8 Gen 2",
                    ram = "12GB",
                    storage = "512GB"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-022-TAB-PRO", "Screen", "12-inch OLED", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-022-TAB-PRO", "Processor", "Snapdragon 8 Gen 2", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-022-TAB-PRO", "RAM", "12GB", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-022-TAB-PRO", "Storage", "512GB", 4, now));
            skuId++;

            // Product 23: Quadcopter UAV Drone - 4 SKUs
            skus.Add(CreateSku(skuId, "SKU-ELEC-023-DRONE", "Quadcopter UAV 4K Camera Drone",
                "Drone with 4K video", 1, "piece", 749.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-ELEC-023-DRONE",
                new
                {
                    camera = "4K 60fps",
                    flightTime = "31 minutes",
                    maxSpeed = "68km/h",
                    transmission = "5km"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-023-DRONE", "Camera", "4K 60fps", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-023-DRONE", "Flight Time", "31 minutes", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-023-DRONE", "Max Speed", "68km/h", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-023-DRONE", "Transmission", "5km", 4, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-ELEC-023-DRONE-8K", "Quadcopter UAV 8K Camera Drone Pro",
                "Professional drone with 8K video", 1, "piece", 999.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-ELEC-023-DRONE-8K",
                new
                {
                    camera = "8K 30fps",
                    flightTime = "46 minutes",
                    maxSpeed = "75km/h",
                    transmission = "10km"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-023-DRONE-8K", "Camera", "8K 30fps", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-023-DRONE-8K", "Flight Time", "46 minutes", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-023-DRONE-8K", "Max Speed", "75km/h", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-023-DRONE-8K", "Transmission", "10km", 4, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-ELEC-023-DRONE-BASIC", "Quadcopter UAV 1080p Camera Drone",
                "Basic drone for beginners", 1, "piece", 399.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-ELEC-023-DRONE-BASIC",
                new
                {
                    camera = "1080p 30fps",
                    flightTime = "20 minutes",
                    maxSpeed = "50km/h",
                    transmission = "2km"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-023-DRONE-BASIC", "Camera", "1080p 30fps", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-023-DRONE-BASIC", "Flight Time", "20 minutes", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-023-DRONE-BASIC", "Max Speed", "50km/h", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-023-DRONE-BASIC", "Transmission", "2km", 4, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-ELEC-023-DRONE-STUDIO", "Quadcopter UAV 6K Studio Camera Drone",
                "Professional studio drone with 6K", 1, "piece", 1499.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-ELEC-023-DRONE-STUDIO",
                new
                {
                    camera = "6K 60fps",
                    flightTime = "55 minutes",
                    maxSpeed = "80km/h",
                    transmission = "15km"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-023-DRONE-STUDIO", "Camera", "6K 60fps", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-023-DRONE-STUDIO", "Flight Time", "55 minutes", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-023-DRONE-STUDIO", "Max Speed", "80km/h", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-023-DRONE-STUDIO", "Transmission", "15km", 4, now));
            skuId++;

            // Product 24: Acer GVB708 Laptop - 4 SKUs
            skus.Add(CreateSku(skuId, "SKU-ELEC-024-LAPTOP", "Acer GVB708 15-inch Laptop Silver",
                "Portable laptop", 1, "piece", 899.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-ELEC-024-LAPTOP",
                new
                {
                    color = "Silver",
                    screen = "15.6-inch FHD",
                    processor = "Intel i7",
                    ram = "16GB",
                    ssd = "512GB"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-024-LAPTOP", "Color", "Silver", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-024-LAPTOP", "Screen", "15.6-inch FHD", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-024-LAPTOP", "Processor", "Intel i7", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-024-LAPTOP", "RAM", "16GB", 4, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-024-LAPTOP", "SSD", "512GB", 5, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-ELEC-024-LAPTOP-BK", "Acer GVB708 15-inch Laptop Black",
                "Portable laptop black", 1, "piece", 899.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-ELEC-024-LAPTOP-BK",
                new
                {
                    color = "Black",
                    screen = "15.6-inch FHD",
                    processor = "Intel i7",
                    ram = "16GB",
                    ssd = "512GB"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-024-LAPTOP-BK", "Color", "Black", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-024-LAPTOP-BK", "Screen", "15.6-inch FHD", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-024-LAPTOP-BK", "Processor", "Intel i7", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-024-LAPTOP-BK", "RAM", "16GB", 4, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-024-LAPTOP-BK", "SSD", "512GB", 5, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-ELEC-024-LAPTOP-32GB", "Acer GVB708 15-inch Laptop 32GB Silver",
                "Portable laptop with more RAM", 1, "piece", 1099.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-ELEC-024-LAPTOP-32GB",
                new
                {
                    color = "Silver",
                    screen = "15.6-inch FHD",
                    processor = "Intel i7",
                    ram = "32GB",
                    ssd = "1TB"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-024-LAPTOP-32GB", "Color", "Silver", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-024-LAPTOP-32GB", "Screen", "15.6-inch FHD", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-024-LAPTOP-32GB", "Processor", "Intel i7", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-024-LAPTOP-32GB", "RAM", "32GB", 4, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-024-LAPTOP-32GB", "SSD", "1TB", 5, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-ELEC-024-LAPTOP-4K", "Acer GVB708 17-inch Laptop 4K Black",
                "Premium portable laptop 4K screen", 1, "piece", 1299.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-ELEC-024-LAPTOP-4K",
                new
                {
                    color = "Black",
                    screen = "17-inch 4K",
                    processor = "Intel i9",
                    ram = "32GB",
                    ssd = "1TB"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-024-LAPTOP-4K", "Color", "Black", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-024-LAPTOP-4K", "Screen", "17-inch 4K", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-024-LAPTOP-4K", "Processor", "Intel i9", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-024-LAPTOP-4K", "RAM", "32GB", 4, now));
            skuSpecs.Add(CreateSkuSpec("SKU-ELEC-024-LAPTOP-4K", "SSD", "1TB", 5, now));
            skuId++;


            // ==================== FOOD & BEVERAGES SKUS (Product IDs 25-42) ====================

            // Product 25: Egoiste Arabica Coffee Beans - 4 SKUs
            skus.Add(CreateSku(skuId, "SKU-FOOD-001-1KG", "Egoiste Arabica Coffee Beans 1kg Premium",
                "Premium arabica coffee beans", 1, "kg", 14.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-FOOD-001-1KG",
                new
                {
                    type = "Arabica",
                    origin = "Brazil",
                    roast = "Medium",
                    weight = "1kg"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-001-1KG", "Type", "Arabica", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-001-1KG", "Origin", "Brazil", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-001-1KG", "Roast", "Medium", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-001-1KG", "Weight", "1kg", 4, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-FOOD-001-500G", "Egoiste Arabica Coffee Beans 500g",
                "Premium arabica coffee beans 500g", 1, "g", 8.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-FOOD-001-500G",
                new
                {
                    type = "Arabica",
                    origin = "Brazil",
                    roast = "Medium",
                    weight = "500g"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-001-500G", "Type", "Arabica", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-001-500G", "Origin", "Brazil", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-001-500G", "Roast", "Medium", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-001-500G", "Weight", "500g", 4, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-FOOD-001-DARK", "Egoiste Arabica Coffee Beans 1kg Dark Roast",
                "Premium arabica coffee dark roast", 1, "kg", 14.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-FOOD-001-DARK",
                new
                {
                    type = "Arabica",
                    origin = "Brazil",
                    roast = "Dark",
                    weight = "1kg"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-001-DARK", "Type", "Arabica", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-001-DARK", "Origin", "Brazil", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-001-DARK", "Roast", "Dark", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-001-DARK", "Weight", "1kg", 4, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-FOOD-001-LIGHT", "Egoiste Arabica Coffee Beans 1kg Light Roast",
                "Premium arabica coffee light roast", 1, "kg", 14.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-FOOD-001-LIGHT",
                new
                {
                    type = "Arabica",
                    origin = "Colombia",
                    roast = "Light",
                    weight = "1kg"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-001-LIGHT", "Type", "Arabica", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-001-LIGHT", "Origin", "Colombia", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-001-LIGHT", "Roast", "Light", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-001-LIGHT", "Weight", "1kg", 4, now));
            skuId++;

            // Product 26: Coca Cola 330ml Can - 4 SKUs
            skus.Add(CreateSku(skuId, "SKU-FOOD-002-24PK", "Coca Cola 330ml Can 24 Pack Classic",
                "Classic cola 24-pack", 1, "pack", 9.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-FOOD-002-24PK",
                new
                {
                    flavor = "Classic",
                    size = "330ml",
                    quantity = 24,
                    calories = "140 per can"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-002-24PK", "Flavor", "Classic", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-002-24PK", "Size", "330ml", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-002-24PK", "Quantity", "24 cans", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-002-24PK", "Calories", "140 per can", 4, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-FOOD-002-12PK", "Coca Cola 330ml Can 12 Pack Classic",
                "Classic cola 12-pack", 1, "pack", 5.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-FOOD-002-12PK",
                new
                {
                    flavor = "Classic",
                    size = "330ml",
                    quantity = 12,
                    calories = "140 per can"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-002-12PK", "Flavor", "Classic", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-002-12PK", "Size", "330ml", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-002-12PK", "Quantity", "12 cans", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-002-12PK", "Calories", "140 per can", 4, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-FOOD-002-ZERO", "Coca Cola Zero Sugar 330ml 24 Pack",
                "Zero sugar cola 24-pack", 1, "pack", 9.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-FOOD-002-ZERO",
                new
                {
                    flavor = "Zero Sugar",
                    size = "330ml",
                    quantity = 24,
                    calories = "0 per can"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-002-ZERO", "Flavor", "Zero Sugar", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-002-ZERO", "Size", "330ml", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-002-ZERO", "Quantity", "24 cans", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-002-ZERO", "Calories", "0 per can", 4, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-FOOD-002-CHERRY", "Coca Cola Cherry 330ml 12 Pack",
                "Cherry cola 12-pack", 1, "pack", 6.49m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-FOOD-002-CHERRY",
                new
                {
                    flavor = "Cherry",
                    size = "330ml",
                    quantity = 12,
                    calories = "140 per can"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-002-CHERRY", "Flavor", "Cherry", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-002-CHERRY", "Size", "330ml", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-002-CHERRY", "Quantity", "12 cans", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-002-CHERRY", "Calories", "140 per can", 4, now));
            skuId++;

            // Product 27: Spry Chewing Gum - 4 SKUs
            skus.Add(CreateSku(skuId, "SKU-FOOD-003-100PK", "Spry Chewing Gum 100 Pack Sugar-Free Mint",
                "Sugar-free mint gum 100-pack", 1, "pack", 7.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-FOOD-003-100PK",
                new
                {
                    flavor = "Mint",
                    quantity = 100,
                    sugarFree = true,
                    calories = "5 per piece"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-003-100PK", "Flavor", "Mint", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-003-100PK", "Quantity", "100 pieces", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-003-100PK", "Sugar-Free", "Yes", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-003-100PK", "Calories", "5 per piece", 4, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-FOOD-003-50PK", "Spry Chewing Gum 50 Pack Sugar-Free Mint",
                "Sugar-free mint gum 50-pack", 1, "pack", 4.49m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-FOOD-003-50PK",
                new
                {
                    flavor = "Mint",
                    quantity = 50,
                    sugarFree = true,
                    calories = "5 per piece"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-003-50PK", "Flavor", "Mint", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-003-50PK", "Quantity", "50 pieces", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-003-50PK", "Sugar-Free", "Yes", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-003-50PK", "Calories", "5 per piece", 4, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-FOOD-003-CINNAMON", "Spry Chewing Gum 100 Pack Cinnamon",
                "Sugar-free cinnamon gum 100-pack", 1, "pack", 7.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-FOOD-003-CINNAMON",
                new
                {
                    flavor = "Cinnamon",
                    quantity = 100,
                    sugarFree = true,
                    calories = "5 per piece"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-003-CINNAMON", "Flavor", "Cinnamon", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-003-CINNAMON", "Quantity", "100 pieces", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-003-CINNAMON", "Sugar-Free", "Yes", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-003-CINNAMON", "Calories", "5 per piece", 4, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-FOOD-003-SPEARMINT", "Spry Chewing Gum 100 Pack Spearmint",
                "Sugar-free spearmint gum 100-pack", 1, "pack", 7.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-FOOD-003-SPEARMINT",
                new
                {
                    flavor = "Spearmint",
                    quantity = 100,
                    sugarFree = true,
                    calories = "5 per piece"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-003-SPEARMINT", "Flavor", "Spearmint", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-003-SPEARMINT", "Quantity", "100 pieces", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-003-SPEARMINT", "Sugar-Free", "Yes", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-003-SPEARMINT", "Calories", "5 per piece", 4, now));
            skuId++;

            // Product 28: Monster Energy - 4 SKUs
            skus.Add(CreateSku(skuId, "SKU-FOOD-004-12PK", "Monster Energy The Doctor 12 Pack",
                "Energy drink 12-pack", 1, "pack", 17.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-FOOD-004-12PK",
                new
                {
                    flavor = "The Doctor",
                    size = "355ml",
                    quantity = 12,
                    caffeine = "160mg per can"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-004-12PK", "Flavor", "The Doctor", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-004-12PK", "Size", "355ml", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-004-12PK", "Quantity", "12 cans", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-004-12PK", "Caffeine", "160mg per can", 4, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-FOOD-004-ORIGINAL", "Monster Energy Original 12 Pack",
                "Original energy drink 12-pack", 1, "pack", 15.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-FOOD-004-ORIGINAL",
                new
                {
                    flavor = "Original",
                    size = "355ml",
                    quantity = 12,
                    caffeine = "160mg per can"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-004-ORIGINAL", "Flavor", "Original", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-004-ORIGINAL", "Size", "355ml", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-004-ORIGINAL", "Quantity", "12 cans", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-004-ORIGINAL", "Caffeine", "160mg per can", 4, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-FOOD-004-ULTRA", "Monster Energy Ultra 12 Pack",
                "Ultra energy drink 12-pack zero sugar", 1, "pack", 15.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-FOOD-004-ULTRA",
                new
                {
                    flavor = "Ultra",
                    size = "355ml",
                    quantity = 12,
                    caffeine = "160mg per can"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-004-ULTRA", "Flavor", "Ultra", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-004-ULTRA", "Size", "355ml", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-004-ULTRA", "Quantity", "12 cans", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-004-ULTRA", "Caffeine", "160mg per can", 4, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-FOOD-004-IMPORT", "Monster Energy Assorted Import 24 Pack",
                "Assorted flavors energy drink 24-pack", 1, "pack", 29.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-FOOD-004-IMPORT",
                new
                {
                    flavor = "Assorted",
                    size = "355ml",
                    quantity = 24,
                    caffeine = "160mg per can"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-004-IMPORT", "Flavor", "Assorted", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-004-IMPORT", "Size", "355ml", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-004-IMPORT", "Quantity", "24 cans", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-004-IMPORT", "Caffeine", "160mg per can", 4, now));
            skuId++;

            // Product 29: Evian Mineral Water - 4 SKUs
            skus.Add(CreateSku(skuId, "SKU-FOOD-005-24PK", "Evian Mineral Water 24 Pack 500ml",
                "Pure mineral water 24-pack", 1, "pack", 5.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-FOOD-005-24PK",
                new
                {
                    type = "Mineral Water",
                    size = "500ml",
                    quantity = 24,
                    source = "French Alps"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-005-24PK", "Type", "Mineral Water", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-005-24PK", "Size", "500ml", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-005-24PK", "Quantity", "24 bottles", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-005-24PK", "Source", "French Alps", 4, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-FOOD-005-1L", "Evian Mineral Water 1L Bottle",
                "Pure mineral water 1L", 1, "bottle", 1.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-FOOD-005-1L",
                new
                {
                    type = "Mineral Water",
                    size = "1L",
                    quantity = 1,
                    source = "French Alps"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-005-1L", "Type", "Mineral Water", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-005-1L", "Size", "1L", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-005-1L", "Quantity", "1 bottle", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-005-1L", "Source", "French Alps", 4, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-FOOD-005-1.5L", "Evian Mineral Water 1.5L Bottle",
                "Pure mineral water 1.5L", 1, "bottle", 2.49m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-FOOD-005-1.5L",
                new
                {
                    type = "Mineral Water",
                    size = "1.5L",
                    quantity = 1,
                    source = "French Alps"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-005-1.5L", "Type", "Mineral Water", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-005-1.5L", "Size", "1.5L", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-005-1.5L", "Quantity", "1 bottle", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-005-1.5L", "Source", "French Alps", 4, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-FOOD-005-12PK-1L", "Evian Mineral Water 12 Pack 1L",
                "Pure mineral water 12x1L", 1, "pack", 10.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-FOOD-005-12PK-1L",
                new
                {
                    type = "Mineral Water",
                    size = "1L",
                    quantity = 12,
                    source = "French Alps"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-005-12PK-1L", "Type", "Mineral Water", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-005-12PK-1L", "Size", "1L", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-005-12PK-1L", "Quantity", "12 bottles", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-005-12PK-1L", "Source", "French Alps", 4, now));
            skuId++;

            // Product 30: Schweppes Lemon Drink - 4 SKUs
            skus.Add(CreateSku(skuId, "SKU-FOOD-006-24PK", "Shweppes Lemon 375ml 24 Pack Soft Drink",
                "Lemon soft drink 24-pack", 1, "pack", 8.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-FOOD-006-24PK",
                new
                {
                    flavor = "Lemon",
                    size = "375ml",
                    quantity = 24,
                    type = "Soft Drink"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-006-24PK", "Flavor", "Lemon", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-006-24PK", "Size", "375ml", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-006-24PK", "Quantity", "24 bottles", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-006-24PK", "Type", "Soft Drink", 4, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-FOOD-006-TONIC", "Schweppes Tonic Water 375ml 12 Pack",
                "Tonic water 12-pack", 1, "pack", 5.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-FOOD-006-TONIC",
                new
                {
                    flavor = "Tonic",
                    size = "375ml",
                    quantity = 12,
                    type = "Soft Drink"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-006-TONIC", "Flavor", "Tonic", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-006-TONIC", "Size", "375ml", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-006-TONIC", "Quantity", "12 bottles", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-006-TONIC", "Type", "Soft Drink", 4, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-FOOD-006-GINGER", "Schweppes Ginger Ale 375ml 12 Pack",
                "Ginger ale 12-pack", 1, "pack", 5.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-FOOD-006-GINGER",
                new
                {
                    flavor = "Ginger Ale",
                    size = "375ml",
                    quantity = 12,
                    type = "Soft Drink"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-006-GINGER", "Flavor", "Ginger Ale", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-006-GINGER", "Size", "375ml", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-006-GINGER", "Quantity", "12 bottles", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-006-GINGER", "Type", "Soft Drink", 4, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-FOOD-006-MIX", "Schweppes Assorted Mix 375ml 24 Pack",
                "Assorted soft drinks 24-pack", 1, "pack", 11.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-FOOD-006-MIX",
                new
                {
                    flavor = "Assorted",
                    size = "375ml",
                    quantity = 24,
                    type = "Soft Drink"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-006-MIX", "Flavor", "Assorted", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-006-MIX", "Size", "375ml", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-006-MIX", "Quantity", "24 bottles", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-006-MIX", "Type", "Soft Drink", 4, now));
            skuId++;

            // Product 31: Dolce Gusto Cappuccino - 4 SKUs
            skus.Add(CreateSku(skuId, "SKU-FOOD-007-16PK", "Dolce Gusto Cappuccino 16 Pack Capsules",
                "Coffee capsules 16-pack", 1, "pack", 6.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-FOOD-007-16PK",
                new
                {
                    flavor = "Cappuccino",
                    quantity = 16,
                    compatibility = "Dolce Gusto",
                    intensity = "7/13"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-007-16PK", "Flavor", "Cappuccino", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-007-16PK", "Quantity", "16 capsules", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-007-16PK", "Compatibility", "Dolce Gusto", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-007-16PK", "Intensity", "7/13", 4, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-FOOD-007-LATTE", "Dolce Gusto Latte Macchiato 16 Pack",
                "Latte coffee capsules 16-pack", 1, "pack", 6.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-FOOD-007-LATTE",
                new
                {
                    flavor = "Latte Macchiato",
                    quantity = 16,
                    compatibility = "Dolce Gusto",
                    intensity = "5/13"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-007-LATTE", "Flavor", "Latte Macchiato", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-007-LATTE", "Quantity", "16 capsules", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-007-LATTE", "Compatibility", "Dolce Gusto", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-007-LATTE", "Intensity", "5/13", 4, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-FOOD-007-ESPRESSO", "Dolce Gusto Espresso 16 Pack",
                "Espresso coffee capsules 16-pack", 1, "pack", 6.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-FOOD-007-ESPRESSO",
                new
                {
                    flavor = "Espresso",
                    quantity = 16,
                    compatibility = "Dolce Gusto",
                    intensity = "11/13"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-007-ESPRESSO", "Flavor", "Espresso", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-007-ESPRESSO", "Quantity", "16 capsules", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-007-ESPRESSO", "Compatibility", "Dolce Gusto", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-007-ESPRESSO", "Intensity", "11/13", 4, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-FOOD-007-BUNDLE", "Dolce Gusto Coffee Bundle 48 Pack Variety",
                "Variety pack 48 capsules 3 flavors", 1, "pack", 18.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-FOOD-007-BUNDLE",
                new
                {
                    flavor = "Variety Pack",
                    quantity = 48,
                    compatibility = "Dolce Gusto",
                    flavors = "Cappuccino, Latte, Espresso"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-007-BUNDLE", "Flavor", "Variety Pack", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-007-BUNDLE", "Quantity", "48 capsules", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-007-BUNDLE", "Compatibility", "Dolce Gusto", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-007-BUNDLE", "Flavors", "Cappuccino, Latte, Espresso", 4, now));
            skuId++;

            // Product 32: BeGood Foods Black Quinoa - 4 SKUs
            skus.Add(CreateSku(skuId, "SKU-FOOD-008-500G", "BeGood Foods Black Quinoa 500g Organic",
                "Organic black quinoa", 1, "g", 4.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-FOOD-008-500G",
                new
                {
                    type = "Black Quinoa",
                    weight = "500g",
                    organic = true,
                    source = "Peru"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-008-500G", "Type", "Black Quinoa", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-008-500G", "Weight", "500g", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-008-500G", "Organic", "Yes", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-008-500G", "Source", "Peru", 4, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-FOOD-008-1KG", "BeGood Foods Black Quinoa 1kg Organic",
                "Organic black quinoa 1kg", 1, "kg", 8.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-FOOD-008-1KG",
                new
                {
                    type = "Black Quinoa",
                    weight = "1kg",
                    organic = true,
                    source = "Peru"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-008-1KG", "Type", "Black Quinoa", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-008-1KG", "Weight", "1kg", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-008-1KG", "Organic", "Yes", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-008-1KG", "Source", "Peru", 4, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-FOOD-008-WHITE", "BeGood Foods White Quinoa 500g Organic",
                "Organic white quinoa", 1, "g", 4.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-FOOD-008-WHITE",
                new
                {
                    type = "White Quinoa",
                    weight = "500g",
                    organic = true,
                    source = "Peru"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-008-WHITE", "Type", "White Quinoa", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-008-WHITE", "Weight", "500g", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-008-WHITE", "Organic", "Yes", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-008-WHITE", "Source", "Peru", 4, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-FOOD-008-MIX", "BeGood Foods Quinoa Mix 500g Organic",
                "Organic mixed quinoa tricolor", 1, "g", 5.49m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-FOOD-008-MIX",
                new
                {
                    type = "Mixed Quinoa",
                    weight = "500g",
                    organic = true,
                    source = "Peru"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-008-MIX", "Type", "Mixed Quinoa", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-008-MIX", "Weight", "500g", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-008-MIX", "Organic", "Yes", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-008-MIX", "Source", "Peru", 4, now));
            skuId++;

            // Product 33: Nordic Oats Gluten Free - 4 SKUs
            skus.Add(CreateSku(skuId, "SKU-FOOD-009-1KG", "Nordic Oats Gluten Free 1kg Bag",
                "Gluten-free oats", 1, "kg", 3.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-FOOD-009-1KG",
                new
                {
                    type = "Oats",
                    weight = "1kg",
                    glutenFree = true,
                    source = "Nordic Regions"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-009-1KG", "Type", "Oats", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-009-1KG", "Weight", "1kg", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-009-1KG", "Gluten-Free", "Yes", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-009-1KG", "Source", "Nordic Regions", 4, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-FOOD-009-500G", "Nordic Oats Gluten Free 500g Bag",
                "Gluten-free oats 500g", 1, "g", 2.49m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-FOOD-009-500G",
                new
                {
                    type = "Oats",
                    weight = "500g",
                    glutenFree = true,
                    source = "Nordic Regions"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-009-500G", "Type", "Oats", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-009-500G", "Weight", "500g", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-009-500G", "Gluten-Free", "Yes", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-009-500G", "Source", "Nordic Regions", 4, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-FOOD-009-ORGANIC", "Nordic Oats Organic Gluten Free 1kg",
                "Organic gluten-free oats", 1, "kg", 4.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-FOOD-009-ORGANIC",
                new
                {
                    type = "Oats",
                    weight = "1kg",
                    glutenFree = true,
                    organic = true,
                    source = "Nordic Regions"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-009-ORGANIC", "Type", "Oats", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-009-ORGANIC", "Weight", "1kg", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-009-ORGANIC", "Gluten-Free", "Yes", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-009-ORGANIC", "Organic", "Yes", 4, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-FOOD-009-2KG", "Nordic Oats Gluten Free 2kg Bag Bulk",
                "Gluten-free oats bulk 2kg", 1, "kg", 6.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-FOOD-009-2KG",
                new
                {
                    type = "Oats",
                    weight = "2kg",
                    glutenFree = true,
                    source = "Nordic Regions"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-009-2KG", "Type", "Oats", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-009-2KG", "Weight", "2kg", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-009-2KG", "Gluten-Free", "Yes", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-009-2KG", "Source", "Nordic Regions", 4, now));
            skuId++;

            // Product 34: Jacobs Milka Instant Coffee - 4 SKUs
            skus.Add(CreateSku(skuId, "SKU-FOOD-010-500G", "Jacobs Milka Instant Coffee 500g Chocolate",
                "Instant coffee with chocolate", 1, "g", 5.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-FOOD-010-500G",
                new
                {
                    flavor = "Chocolate",
                    weight = "500g",
                    type = "Instant Coffee",
                    intensity = "Medium"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-010-500G", "Flavor", "Chocolate", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-010-500G", "Weight", "500g", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-010-500G", "Type", "Instant Coffee", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-010-500G", "Intensity", "Medium", 4, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-FOOD-010-CAPPUCCINO", "Jacobs Cappuccino Instant Coffee 500g",
                "Instant cappuccino coffee", 1, "g", 5.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-FOOD-010-CAPPUCCINO",
                new
                {
                    flavor = "Cappuccino",
                    weight = "500g",
                    type = "Instant Coffee",
                    intensity = "Medium"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-010-CAPPUCCINO", "Flavor", "Cappuccino", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-010-CAPPUCCINO", "Weight", "500g", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-010-CAPPUCCINO", "Type", "Instant Coffee", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-010-CAPPUCCINO", "Intensity", "Medium", 4, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-FOOD-010-CLASSIC", "Jacobs Classic Instant Coffee 200g",
                "Classic instant coffee small size", 1, "g", 2.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-FOOD-010-CLASSIC",
                new
                {
                    flavor = "Classic",
                    weight = "200g",
                    type = "Instant Coffee",
                    intensity = "Strong"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-010-CLASSIC", "Flavor", "Classic", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-010-CLASSIC", "Weight", "200g", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-010-CLASSIC", "Type", "Instant Coffee", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-010-CLASSIC", "Intensity", "Strong", 4, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-FOOD-010-LATTE", "Jacobs Latte Instant Coffee 500g",
                "Instant latte coffee", 1, "g", 5.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-FOOD-010-LATTE",
                new
                {
                    flavor = "Latte",
                    weight = "500g",
                    type = "Instant Coffee",
                    intensity = "Light"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-010-LATTE", "Flavor", "Latte", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-010-LATTE", "Weight", "500g", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-010-LATTE", "Type", "Instant Coffee", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-010-LATTE", "Intensity", "Light", 4, now));
            skuId++;

            // Product 35: Goodwill Sanca Olive Oil - 4 SKUs
            skus.Add(CreateSku(skuId, "SKU-FOOD-011-5L", "Goodwill Sanca Olive Oil 5L Extra Virgin",
                "Extra virgin olive oil", 1, "L", 19.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-FOOD-011-5L",
                new
                {
                    type = "Extra Virgin",
                    volume = "5L",
                    origin = "Spain",
                    acidity = "0.3%"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-011-5L", "Type", "Extra Virgin", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-011-5L", "Volume", "5L", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-011-5L", "Origin", "Spain", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-011-5L", "Acidity", "0.3%", 4, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-FOOD-011-1L", "Goodwill Sanca Olive Oil 1L Extra Virgin",
                "Extra virgin olive oil 1L", 1, "L", 5.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-FOOD-011-1L",
                new
                {
                    type = "Extra Virgin",
                    volume = "1L",
                    origin = "Spain",
                    acidity = "0.3%"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-011-1L", "Type", "Extra Virgin", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-011-1L", "Volume", "1L", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-011-1L", "Origin", "Spain", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-011-1L", "Acidity", "0.3%", 4, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-FOOD-011-500ML", "Goodwill Sanca Olive Oil 500ml Premium",
                "Extra virgin olive oil premium 500ml", 1, "ml", 3.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-FOOD-011-500ML",
                new
                {
                    type = "Extra Virgin Premium",
                    volume = "500ml",
                    origin = "Spain",
                    acidity = "0.2%"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-011-500ML", "Type", "Extra Virgin Premium", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-011-500ML", "Volume", "500ml", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-011-500ML", "Origin", "Spain", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-011-500ML", "Acidity", "0.2%", 4, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-FOOD-011-3L", "Goodwill Sanca Olive Oil 3L Virgin",
                "Virgin olive oil 3L bulk", 1, "L", 12.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-FOOD-011-3L",
                new
                {
                    type = "Virgin",
                    volume = "3L",
                    origin = "Spain",
                    acidity = "0.5%"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-011-3L", "Type", "Virgin", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-011-3L", "Volume", "3L", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-011-3L", "Origin", "Spain", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-011-3L", "Acidity", "0.5%", 4, now));
            skuId++;

            // Product 36: Pergale Picks Strawberry Jam - 4 SKUs
            skus.Add(CreateSku(skuId, "SKU-FOOD-012-1KG", "Pergale Picks Strawberry 1kg Preserves",
                "Strawberry preserves", 1, "kg", 6.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-FOOD-012-1KG",
                new
                {
                    flavor = "Strawberry",
                    weight = "1kg",
                    type = "Preserves",
                    sugar = "Natural"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-012-1KG", "Flavor", "Strawberry", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-012-1KG", "Weight", "1kg", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-012-1KG", "Type", "Preserves", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-012-1KG", "Sugar", "Natural", 4, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-FOOD-012-400G", "Pergale Picks Strawberry 400g Jam",
                "Strawberry jam 400g", 1, "g", 3.49m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-FOOD-012-400G",
                new
                {
                    flavor = "Strawberry",
                    weight = "400g",
                    type = "Jam",
                    sugar = "Natural"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-012-400G", "Flavor", "Strawberry", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-012-400G", "Weight", "400g", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-012-400G", "Type", "Jam", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-012-400G", "Sugar", "Natural", 4, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-FOOD-012-RASPBERRY", "Pergale Picks Raspberry 1kg Preserves",
                "Raspberry preserves", 1, "kg", 6.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-FOOD-012-RASPBERRY",
                new
                {
                    flavor = "Raspberry",
                    weight = "1kg",
                    type = "Preserves",
                    sugar = "Natural"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-012-RASPBERRY", "Flavor", "Raspberry", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-012-RASPBERRY", "Weight", "1kg", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-012-RASPBERRY", "Type", "Preserves", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-012-RASPBERRY", "Sugar", "Natural", 4, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-FOOD-012-BLUEBERRY", "Pergale Picks Blueberry 1kg Preserves",
                "Blueberry preserves", 1, "kg", 7.49m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-FOOD-012-BLUEBERRY",
                new
                {
                    flavor = "Blueberry",
                    weight = "1kg",
                    type = "Preserves",
                    sugar = "Natural"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-012-BLUEBERRY", "Flavor", "Blueberry", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-012-BLUEBERRY", "Weight", "1kg", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-012-BLUEBERRY", "Type", "Preserves", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-012-BLUEBERRY", "Sugar", "Natural", 4, now));
            skuId++;

            // Product 37: Skittles Fruitty Candy - 4 SKUs
            skus.Add(CreateSku(skuId, "SKU-FOOD-013-FAMILY", "Skittles Fruitty Family Pack Rainbow",
                "Fruit candy assortment", 1, "pack", 3.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-FOOD-013-FAMILY",
                new
                {
                    type = "Candy",
                    flavors = "Mixed Fruits",
                    size = "Family Pack",
                    colors = "Rainbow"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-013-FAMILY", "Type", "Candy", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-013-FAMILY", "Flavors", "Mixed Fruits", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-013-FAMILY", "Size", "Family Pack", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-013-FAMILY", "Colors", "Rainbow", 4, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-FOOD-013-SINGLE", "Skittles Fruitty Single Pack",
                "Fruit candy single pack", 1, "pack", 0.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-FOOD-013-SINGLE",
                new
                {
                    type = "Candy",
                    flavors = "Mixed Fruits",
                    size = "Single Pack",
                    colors = "Rainbow"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-013-SINGLE", "Type", "Candy", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-013-SINGLE", "Flavors", "Mixed Fruits", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-013-SINGLE", "Size", "Single Pack", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-013-SINGLE", "Colors", "Rainbow", 4, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-FOOD-013-TROPICAL", "Skittles Tropical Flavor Pack",
                "Tropical fruit candy assortment", 1, "pack", 3.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-FOOD-013-TROPICAL",
                new
                {
                    type = "Candy",
                    flavors = "Tropical Fruits",
                    size = "Family Pack",
                    colors = "Tropical"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-013-TROPICAL", "Type", "Candy", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-013-TROPICAL", "Flavors", "Tropical Fruits", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-013-TROPICAL", "Size", "Family Pack", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-013-TROPICAL", "Colors", "Tropical", 4, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-FOOD-013-WILDBERRY", "Skittles Wild Berry Flavor Pack",
                "Wild berry candy assortment", 1, "pack", 3.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-FOOD-013-WILDBERRY",
                new
                {
                    type = "Candy",
                    flavors = "Wild Berry",
                    size = "Family Pack",
                    colors = "Berry Tones"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-013-WILDBERRY", "Type", "Candy", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-013-WILDBERRY", "Flavors", "Wild Berry", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-013-WILDBERRY", "Size", "Family Pack", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-013-WILDBERRY", "Colors", "Berry Tones", 4, now));
            skuId++;

            // Product 38: Jelly Bean Assortment - 4 SKUs
            skus.Add(CreateSku(skuId, "SKU-FOOD-014-CUP", "Jelly Bean Assortment Cup Gourmet Mix",
                "Gourmet jelly bean mix", 1, "cup", 2.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-FOOD-014-CUP",
                new
                {
                    type = "Jelly Beans",
                    flavors = "Assorted",
                    container = "Cup",
                    weight = "150g"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-014-CUP", "Type", "Jelly Beans", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-014-CUP", "Flavors", "Assorted", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-014-CUP", "Container", "Cup", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-014-CUP", "Weight", "150g", 4, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-FOOD-014-BULK", "Jelly Bean Bulk 500g Assorted",
                "Bulk jelly bean mix 500g", 1, "g", 4.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-FOOD-014-BULK",
                new
                {
                    type = "Jelly Beans",
                    flavors = "Assorted",
                    container = "Bag",
                    weight = "500g"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-014-BULK", "Type", "Jelly Beans", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-014-BULK", "Flavors", "Assorted", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-014-BULK", "Container", "Bag", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-014-BULK", "Weight", "500g", 4, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-FOOD-014-SOUR", "Jelly Bean Sour 150g Cup",
                "Sour jelly bean mix 150g", 1, "cup", 2.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-FOOD-014-SOUR",
                new
                {
                    type = "Jelly Beans",
                    flavors = "Sour",
                    container = "Cup",
                    weight = "150g"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-014-SOUR", "Type", "Jelly Beans", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-014-SOUR", "Flavors", "Sour", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-014-SOUR", "Container", "Cup", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-014-SOUR", "Weight", "150g", 4, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-FOOD-014-TROPICAL", "Jelly Bean Tropical 150g Cup",
                "Tropical jelly bean mix 150g", 1, "cup", 2.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-FOOD-014-TROPICAL",
                new
                {
                    type = "Jelly Beans",
                    flavors = "Tropical",
                    container = "Cup",
                    weight = "150g"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-014-TROPICAL", "Type", "Jelly Beans", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-014-TROPICAL", "Flavors", "Tropical", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-014-TROPICAL", "Container", "Cup", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-014-TROPICAL", "Weight", "150g", 4, now));
            skuId++;

            // Product 39: M&M Peanut Chocolate - 4 SKUs
            skus.Add(CreateSku(skuId, "SKU-FOOD-015-1KG", "M&M Peanut Chocolate 1kg Large",
                "Peanut chocolate candies", 1, "kg", 8.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-FOOD-015-1KG",
                new
                {
                    flavor = "Peanut",
                    weight = "1kg",
                    coating = "Chocolate",
                    size = "Large"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-015-1KG", "Flavor", "Peanut", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-015-1KG", "Weight", "1kg", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-015-1KG", "Coating", "Chocolate", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-015-1KG", "Size", "Large", 4, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-FOOD-015-PLAIN", "M&M Plain Chocolate 1kg Large",
                "Plain chocolate candies", 1, "kg", 8.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-FOOD-015-PLAIN",
                new
                {
                    flavor = "Plain",
                    weight = "1kg",
                    coating = "Chocolate",
                    size = "Large"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-015-PLAIN", "Flavor", "Plain", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-015-PLAIN", "Weight", "1kg", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-015-PLAIN", "Coating", "Chocolate", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-015-PLAIN", "Size", "Large", 4, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-FOOD-015-CRISPY", "M&M Crispy Chocolate 1kg Large",
                "Crispy chocolate candies", 1, "kg", 8.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-FOOD-015-CRISPY",
                new
                {
                    flavor = "Crispy",
                    weight = "1kg",
                    coating = "Chocolate",
                    size = "Large"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-015-CRISPY", "Flavor", "Crispy", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-015-CRISPY", "Weight", "1kg", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-015-CRISPY", "Coating", "Chocolate", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-015-CRISPY", "Size", "Large", 4, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-FOOD-015-500G", "M&M Peanut Chocolate 500g Medium",
                "Peanut chocolate candies 500g", 1, "g", 4.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-FOOD-015-500G",
                new
                {
                    flavor = "Peanut",
                    weight = "500g",
                    coating = "Chocolate",
                    size = "Medium"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-015-500G", "Flavor", "Peanut", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-015-500G", "Weight", "500g", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-015-500G", "Coating", "Chocolate", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-015-500G", "Size", "Medium", 4, now));
            skuId++;

            // Product 40: Guylian Seashells Belgian Chocolate - 4 SKUs
            skus.Add(CreateSku(skuId, "SKU-FOOD-016-BOX", "Guylian Seashells Belgian Chocolate Premium",
                "Belgian chocolate seashells", 1, "box", 9.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-FOOD-016-BOX",
                new
                {
                    type = "Belgian Chocolate",
                    shape = "Seashell",
                    pieces = 20,
                    cacao = "High"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-016-BOX", "Type", "Belgian Chocolate", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-016-BOX", "Shape", "Seashell", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-016-BOX", "Pieces", "20", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-016-BOX", "Cacao", "High", 4, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-FOOD-016-DOUBLE", "Guylian Seashells Belgian Chocolate Double Pack",
                "Belgian chocolate seashells double", 1, "pack", 17.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-FOOD-016-DOUBLE",
                new
                {
                    type = "Belgian Chocolate",
                    shape = "Seashell",
                    pieces = 40,
                    cacao = "High"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-016-DOUBLE", "Type", "Belgian Chocolate", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-016-DOUBLE", "Shape", "Seashell", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-016-DOUBLE", "Pieces", "40", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-016-DOUBLE", "Cacao", "High", 4, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-FOOD-016-DARK", "Guylian Dark Seashells Belgian Chocolate",
                "Dark Belgian chocolate seashells", 1, "box", 9.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-FOOD-016-DARK",
                new
                {
                    type = "Dark Belgian Chocolate",
                    shape = "Seashell",
                    pieces = 20,
                    cacao = "70%"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-016-DARK", "Type", "Dark Belgian Chocolate", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-016-DARK", "Shape", "Seashell", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-016-DARK", "Pieces", "20", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-016-DARK", "Cacao", "70%", 4, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-FOOD-016-ASSORTED", "Guylian Assorted Pralines Belgian Chocolate",
                "Assorted Belgian chocolate pralines", 1, "box", 11.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-FOOD-016-ASSORTED",
                new
                {
                    type = "Belgian Chocolate Mix",
                    shape = "Assorted",
                    pieces = 24,
                    cacao = "Varies"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-016-ASSORTED", "Type", "Belgian Chocolate Mix", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-016-ASSORTED", "Shape", "Assorted", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-016-ASSORTED", "Pieces", "24", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-016-ASSORTED", "Cacao", "Varies", 4, now));
            skuId++;

            // Product 41: Chocolat de Napoleon Truffles - 4 SKUs
            skus.Add(CreateSku(skuId, "SKU-FOOD-017-BOX", "Chocolat de Napoleon Truffles Luxury Assorted",
                "Luxury chocolate truffles", 1, "box", 14.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-FOOD-017-BOX",
                new
                {
                    type = "Chocolate Truffles",
                    flavor = "Assorted",
                    pieces = 16,
                    premium = true
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-017-BOX", "Type", "Chocolate Truffles", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-017-BOX", "Flavor", "Assorted", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-017-BOX", "Pieces", "16", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-017-BOX", "Premium", "Yes", 4, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-FOOD-017-24PC", "Chocolat de Napoleon Truffles 24 Pieces",
                "Luxury chocolate truffles 24pc", 1, "box", 19.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-FOOD-017-24PC",
                new
                {
                    type = "Chocolate Truffles",
                    flavor = "Assorted",
                    pieces = 24,
                    premium = true
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-017-24PC", "Type", "Chocolate Truffles", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-017-24PC", "Flavor", "Assorted", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-017-24PC", "Pieces", "24", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-017-24PC", "Premium", "Yes", 4, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-FOOD-017-DARK", "Chocolat de Napoleon Dark Truffles 16 Pieces",
                "Dark chocolate truffles", 1, "box", 14.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-FOOD-017-DARK",
                new
                {
                    type = "Dark Chocolate Truffles",
                    flavor = "Assorted Dark",
                    pieces = 16,
                    premium = true
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-017-DARK", "Type", "Dark Chocolate Truffles", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-017-DARK", "Flavor", "Assorted Dark", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-017-DARK", "Pieces", "16", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-017-DARK", "Premium", "Yes", 4, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-FOOD-017-SUPREME", "Chocolat de Napoleon Supreme Truffles 32 Pieces",
                "Supreme chocolate truffles premium", 1, "box", 27.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-FOOD-017-SUPREME",
                new
                {
                    type = "Chocolate Truffles Supreme",
                    flavor = "Luxury Assorted",
                    pieces = 32,
                    premium = true
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-017-SUPREME", "Type", "Chocolate Truffles Supreme", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-017-SUPREME", "Flavor", "Luxury Assorted", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-017-SUPREME", "Pieces", "32", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-017-SUPREME", "Premium", "Yes", 4, now));
            skuId++;

            // Product 42: Ferrero Rocher - 4 SKUs
            skus.Add(CreateSku(skuId, "SKU-FOOD-018-16PK", "Ferrero Rocher 16 Pack Golden Hazelnut",
                "Golden hazelnut chocolates", 1, "pack", 4.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-FOOD-018-16PK",
                new
                {
                    flavor = "Hazelnut",
                    quantity = 16,
                    coating = "Golden",
                    filling = "Hazelnut & Wafer"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-018-16PK", "Flavor", "Hazelnut", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-018-16PK", "Quantity", "16 pieces", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-018-16PK", "Coating", "Golden", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-018-16PK", "Filling", "Hazelnut & Wafer", 4, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-FOOD-018-24PK", "Ferrero Rocher 24 Pack Golden Hazelnut",
                "Golden hazelnut chocolates 24pc", 1, "pack", 6.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-FOOD-018-24PK",
                new
                {
                    flavor = "Hazelnut",
                    quantity = 24,
                    coating = "Golden",
                    filling = "Hazelnut & Wafer"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-018-24PK", "Flavor", "Hazelnut", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-018-24PK", "Quantity", "24 pieces", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-018-24PK", "Coating", "Golden", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-018-24PK", "Filling", "Hazelnut & Wafer", 4, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-FOOD-018-DARK", "Ferrero Rocher Dark 16 Pack",
                "Dark chocolate hazelnut", 1, "pack", 4.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-FOOD-018-DARK",
                new
                {
                    flavor = "Dark Hazelnut",
                    quantity = 16,
                    coating = "Dark",
                    filling = "Hazelnut & Wafer"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-018-DARK", "Flavor", "Dark Hazelnut", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-018-DARK", "Quantity", "16 pieces", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-018-DARK", "Coating", "Dark", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-018-DARK", "Filling", "Hazelnut & Wafer", 4, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-FOOD-018-BOX", "Ferrero Rocher Box Assortment 32 Pieces",
                "Assorted Ferrero chocolates luxury box", 1, "box", 12.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-FOOD-018-BOX",
                new
                {
                    flavor = "Assorted",
                    quantity = 32,
                    coating = "Mixed",
                    gift_ready = true
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-018-BOX", "Flavor", "Assorted", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-018-BOX", "Quantity", "32 pieces", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-018-BOX", "Coating", "Mixed", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FOOD-018-BOX", "Gift Ready", "Yes", 4, now));
            skuId++;


            // ==================== FASHION SKUS (Product IDs 43-54) ====================

            // Product 43: Levis Issue Backpack - 4 SKUs (FASHION)
            skus.Add(CreateSku(skuId, "SKU-FASH-001-BK", "Levis Issue Backpack Black 30L",
                "Canvas backpack", 1, "piece", 49.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-FASH-001-BK",
                new
                {
                    color = "Black",
                    material = "Canvas",
                    capacity = "30L",
                    style = "Classic"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-001-BK", "Color", "Black", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-001-BK", "Material", "Canvas", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-001-BK", "Capacity", "30L", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-001-BK", "Style", "Classic", 4, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-FASH-001-NAVY", "Levis Issue Backpack Navy 30L",
                "Canvas backpack navy", 1, "piece", 49.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-FASH-001-NAVY",
                new
                {
                    color = "Navy",
                    material = "Canvas",
                    capacity = "30L",
                    style = "Classic"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-001-NAVY", "Color", "Navy", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-001-NAVY", "Material", "Canvas", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-001-NAVY", "Capacity", "30L", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-001-NAVY", "Style", "Classic", 4, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-FASH-001-KHAKI", "Levis Issue Backpack Khaki 30L",
                "Canvas backpack khaki", 1, "piece", 49.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-FASH-001-KHAKI",
                new
                {
                    color = "Khaki",
                    material = "Canvas",
                    capacity = "30L",
                    style = "Classic"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-001-KHAKI", "Color", "Khaki", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-001-KHAKI", "Material", "Canvas", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-001-KHAKI", "Capacity", "30L", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-001-KHAKI", "Style", "Classic", 4, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-FASH-001-40L", "Levis Issue Backpack Black 40L Large",
                "Canvas backpack large", 1, "piece", 59.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-FASH-001-40L",
                new
                {
                    color = "Black",
                    material = "Canvas",
                    capacity = "40L",
                    style = "Classic"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-001-40L", "Color", "Black", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-001-40L", "Material", "Canvas", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-001-40L", "Capacity", "40L", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-001-40L", "Style", "Classic", 4, now));
            skuId++;

            // Product 44: SNSY Fancy Woman Sandals - 4 SKUs
            skus.Add(CreateSku(skuId, "SKU-FASH-002-RD-36", "SNSY Fancy Red Woman Sandals Size 36",
                "Women's red sandals size 36", 1, "piece", 24.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-FASH-002-RD-36",
                new
                {
                    color = "Red",
                    gender = "Women",
                    material = "Leather",
                    size = "36"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-002-RD-36", "Color", "Red", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-002-RD-36", "Gender", "Women", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-002-RD-36", "Material", "Leather", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-002-RD-36", "Size", "36", 4, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-FASH-002-RD-38", "SNSY Fancy Red Woman Sandals Size 38",
                "Women's red sandals size 38", 1, "piece", 24.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-FASH-002-RD-38",
                new
                {
                    color = "Red",
                    gender = "Women",
                    material = "Leather",
                    size = "38"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-002-RD-38", "Color", "Red", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-002-RD-38", "Gender", "Women", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-002-RD-38", "Material", "Leather", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-002-RD-38", "Size", "38", 4, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-FASH-002-RD-40", "SNSY Fancy Red Woman Sandals Size 40",
                "Women's red sandals size 40", 1, "piece", 24.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-FASH-002-RD-40",
                new
                {
                    color = "Red",
                    gender = "Women",
                    material = "Leather",
                    size = "40"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-002-RD-40", "Color", "Red", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-002-RD-40", "Gender", "Women", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-002-RD-40", "Material", "Leather", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-002-RD-40", "Size", "40", 4, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-FASH-002-BK", "SNSY Fancy Black Woman Sandals",
                "Women's black sandals", 1, "piece", 24.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-FASH-002-BK",
                new
                {
                    color = "Black",
                    gender = "Women",
                    material = "Leather",
                    size = "Various"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-002-BK", "Color", "Black", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-002-BK", "Gender", "Women", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-002-BK", "Material", "Leather", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-002-BK", "Size", "Various", 4, now));
            skuId++;

            // Product 45: Levis Classic Red Hoodie - 4 SKUs
            skus.Add(CreateSku(skuId, "SKU-FASH-003-RD-S", "Levis 1998 Classic Red Hoodie Size S",
                "Cotton red hoodie small", 1, "piece", 34.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-FASH-003-RD-S",
                new
                {
                    color = "Red",
                    type = "Hoodie",
                    material = "Cotton",
                    size = "S"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-003-RD-S", "Color", "Red", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-003-RD-S", "Type", "Hoodie", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-003-RD-S", "Material", "Cotton", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-003-RD-S", "Size", "S", 4, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-FASH-003-RD-M", "Levis 1998 Classic Red Hoodie Size M",
                "Cotton red hoodie medium", 1, "piece", 34.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-FASH-003-RD-M",
                new
                {
                    color = "Red",
                    type = "Hoodie",
                    material = "Cotton",
                    size = "M"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-003-RD-M", "Color", "Red", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-003-RD-M", "Type", "Hoodie", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-003-RD-M", "Material", "Cotton", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-003-RD-M", "Size", "M", 4, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-FASH-003-RD-L", "Levis 1998 Classic Red Hoodie Size L",
                "Cotton red hoodie large", 1, "piece", 34.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-FASH-003-RD-L",
                new
                {
                    color = "Red",
                    type = "Hoodie",
                    material = "Cotton",
                    size = "L"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-003-RD-L", "Color", "Red", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-003-RD-L", "Type", "Hoodie", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-003-RD-L", "Material", "Cotton", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-003-RD-L", "Size", "L", 4, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-FASH-003-BLK", "Levis 1998 Classic Black Hoodie",
                "Cotton black hoodie", 1, "piece", 34.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-FASH-003-BLK",
                new
                {
                    color = "Black",
                    type = "Hoodie",
                    material = "Cotton",
                    size = "Various"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-003-BLK", "Color", "Black", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-003-BLK", "Type", "Hoodie", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-003-BLK", "Material", "Cotton", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-003-BLK", "Size", "Various", 4, now));
            skuId++;

            // Product 46: Traum Signature Graffiti Hat - 4 SKUs
            skus.Add(CreateSku(skuId, "SKU-FASH-004-GRF-BK", "Traum Signature Graffiti Hat Black Baseball",
                "Graffiti baseball cap black", 1, "piece", 19.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-FASH-004-GRF-BK",
                new
                {
                    type = "Baseball Cap",
                    style = "Graffiti",
                    material = "Cotton",
                    color = "Black"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-004-GRF-BK", "Type", "Baseball Cap", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-004-GRF-BK", "Style", "Graffiti", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-004-GRF-BK", "Material", "Cotton", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-004-GRF-BK", "Color", "Black", 4, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-FASH-004-GRF-WHI", "Traum Signature Graffiti Hat White Baseball",
                "Graffiti baseball cap white", 1, "piece", 19.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-FASH-004-GRF-WHI",
                new
                {
                    type = "Baseball Cap",
                    style = "Graffiti",
                    material = "Cotton",
                    color = "White"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-004-GRF-WHI", "Type", "Baseball Cap", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-004-GRF-WHI", "Style", "Graffiti", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-004-GRF-WHI", "Material", "Cotton", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-004-GRF-WHI", "Color", "White", 4, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-FASH-004-GRF-RED", "Traum Signature Graffiti Hat Red Baseball",
                "Graffiti baseball cap red", 1, "piece", 19.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-FASH-004-GRF-RED",
                new
                {
                    type = "Baseball Cap",
                    style = "Graffiti",
                    material = "Cotton",
                    color = "Red"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-004-GRF-RED", "Type", "Baseball Cap", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-004-GRF-RED", "Style", "Graffiti", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-004-GRF-RED", "Material", "Cotton", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-004-GRF-RED", "Color", "Red", 4, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-FASH-004-CLASSIC", "Traum Classic Snapback Hat Baseball",
                "Classic baseball snapback cap", 1, "piece", 16.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-FASH-004-CLASSIC",
                new
                {
                    type = "Baseball Cap",
                    style = "Classic",
                    material = "Cotton",
                    adjustable = true
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-004-CLASSIC", "Type", "Baseball Cap", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-004-CLASSIC", "Style", "Classic", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-004-CLASSIC", "Material", "Cotton", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-004-CLASSIC", "Adjustable", "Yes", 4, now));
            skuId++;

            // Product 47: Traum Yellow Umbrella - 4 SKUs
            skus.Add(CreateSku(skuId, "SKU-FASH-005-YL", "Traum So Color Yellow Umbrella Compact",
                "Bright yellow umbrella", 1, "piece", 14.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-FASH-005-YL",
                new
                {
                    color = "Yellow",
                    type = "Compact",
                    diameter = "95cm",
                    waterproof = true
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-005-YL", "Color", "Yellow", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-005-YL", "Type", "Compact", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-005-YL", "Diameter", "95cm", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-005-YL", "Waterproof", "Yes", 4, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-FASH-005-BL", "Traum So Color Blue Umbrella Compact",
                "Bright blue umbrella", 1, "piece", 14.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-FASH-005-BL",
                new
                {
                    color = "Blue",
                    type = "Compact",
                    diameter = "95cm",
                    waterproof = true
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-005-BL", "Color", "Blue", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-005-BL", "Type", "Compact", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-005-BL", "Diameter", "95cm", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-005-BL", "Waterproof", "Yes", 4, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-FASH-005-RED", "Traum So Color Red Umbrella Compact",
                "Bright red umbrella", 1, "piece", 14.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-FASH-005-RED",
                new
                {
                    color = "Red",
                    type = "Compact",
                    diameter = "95cm",
                    waterproof = true
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-005-RED", "Color", "Red", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-005-RED", "Type", "Compact", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-005-RED", "Diameter", "95cm", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-005-RED", "Waterproof", "Yes", 4, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-FASH-005-AUTO", "Traum Auto Open Yellow Umbrella Large",
                "Yellow umbrella with auto open", 1, "piece", 19.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-FASH-005-AUTO",
                new
                {
                    color = "Yellow",
                    type = "Auto Open",
                    diameter = "110cm",
                    waterproof = true
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-005-AUTO", "Color", "Yellow", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-005-AUTO", "Type", "Auto Open", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-005-AUTO", "Diameter", "110cm", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-005-AUTO", "Waterproof", "Yes", 4, now));
            skuId++;

            // Product 48: Puma Ocean Colors Backpack - 4 SKUs
            skus.Add(CreateSku(skuId, "SKU-FASH-006-OC", "Puma Ocean Colors City Backpack 25L",
                "Puma ocean backpack", 1, "piece", 39.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-FASH-006-OC",
                new
                {
                    color = "Ocean Blue",
                    brand = "Puma",
                    capacity = "25L",
                    material = "Polyester"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-006-OC", "Color", "Ocean Blue", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-006-OC", "Brand", "Puma", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-006-OC", "Capacity", "25L", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-006-OC", "Material", "Polyester", 4, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-FASH-006-BK", "Puma Black City Backpack 25L",
                "Puma black backpack", 1, "piece", 39.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-FASH-006-BK",
                new
                {
                    color = "Black",
                    brand = "Puma",
                    capacity = "25L",
                    material = "Polyester"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-006-BK", "Color", "Black", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-006-BK", "Brand", "Puma", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-006-BK", "Capacity", "25L", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-006-BK", "Material", "Polyester", 4, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-FASH-006-GR", "Puma Grey City Backpack 25L",
                "Puma grey backpack", 1, "piece", 39.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-FASH-006-GR",
                new
                {
                    color = "Grey",
                    brand = "Puma",
                    capacity = "25L",
                    material = "Polyester"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-006-GR", "Color", "Grey", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-006-GR", "Brand", "Puma", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-006-GR", "Capacity", "25L", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-006-GR", "Material", "Polyester", 4, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-FASH-006-LARGE", "Puma Ocean Colors Backpack 35L Large",
                "Puma ocean large backpack", 1, "piece", 49.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-FASH-006-LARGE",
                new
                {
                    color = "Ocean Blue",
                    brand = "Puma",
                    capacity = "35L",
                    material = "Polyester"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-006-LARGE", "Color", "Ocean Blue", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-006-LARGE", "Brand", "Puma", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-006-LARGE", "Capacity", "35L", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-006-LARGE", "Material", "Polyester", 4, now));
            skuId++;

            // Product 49: Classic Black Sneakers - 4 SKUs
            skus.Add(CreateSku(skuId, "SKU-FASH-007-BK-38", "Classic Black Sneakers Unisex Size 38",
                "Black canvas sneakers size 38", 1, "piece", 29.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-FASH-007-BK-38",
                new
                {
                    color = "Black",
                    type = "Sneakers",
                    gender = "Unisex",
                    size = "38"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-007-BK-38", "Color", "Black", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-007-BK-38", "Type", "Sneakers", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-007-BK-38", "Gender", "Unisex", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-007-BK-38", "Size", "38", 4, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-FASH-007-BK-42", "Classic Black Sneakers Unisex Size 42",
                "Black canvas sneakers size 42", 1, "piece", 29.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-FASH-007-BK-42",
                new
                {
                    color = "Black",
                    type = "Sneakers",
                    gender = "Unisex",
                    size = "42"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-007-BK-42", "Color", "Black", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-007-BK-42", "Type", "Sneakers", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-007-BK-42", "Gender", "Unisex", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-007-BK-42", "Size", "42", 4, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-FASH-007-WH", "Classic White Sneakers Unisex Canvas",
                "White canvas sneakers", 1, "piece", 29.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-FASH-007-WH",
                new
                {
                    color = "White",
                    type = "Sneakers",
                    gender = "Unisex",
                    material = "Canvas"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-007-WH", "Color", "White", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-007-WH", "Type", "Sneakers", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-007-WH", "Gender", "Unisex", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-007-WH", "Material", "Canvas", 4, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-FASH-007-NAVY", "Classic Navy Sneakers Unisex Canvas",
                "Navy canvas sneakers", 1, "piece", 29.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-FASH-007-NAVY",
                new
                {
                    color = "Navy",
                    type = "Sneakers",
                    gender = "Unisex",
                    material = "Canvas"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-007-NAVY", "Color", "Navy", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-007-NAVY", "Type", "Sneakers", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-007-NAVY", "Gender", "Unisex", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-007-NAVY", "Material", "Canvas", 4, now));
            skuId++;

            // Product 50: Crocs Unicorn Dreams - 4 SKUs
            skus.Add(CreateSku(skuId, "SKU-FASH-008-UNI-35", "Crocs Pastels Unicorn Dreams Size 35",
                "Unicorn themed Crocs size 35", 1, "piece", 44.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-FASH-008-UNI-35",
                new
                {
                    color = "Pastel",
                    theme = "Unicorn",
                    type = "Clogs",
                    size = "35"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-008-UNI-35", "Color", "Pastel", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-008-UNI-35", "Theme", "Unicorn", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-008-UNI-35", "Type", "Clogs", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-008-UNI-35", "Size", "35", 4, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-FASH-008-UNI-38", "Crocs Pastels Unicorn Dreams Size 38",
                "Unicorn themed Crocs size 38", 1, "piece", 44.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-FASH-008-UNI-38",
                new
                {
                    color = "Pastel",
                    theme = "Unicorn",
                    type = "Clogs",
                    size = "38"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-008-UNI-38", "Color", "Pastel", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-008-UNI-38", "Theme", "Unicorn", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-008-UNI-38", "Type", "Clogs", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-008-UNI-38", "Size", "38", 4, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-FASH-008-UNI-41", "Crocs Pastels Unicorn Dreams Size 41",
                "Unicorn themed Crocs size 41", 1, "piece", 44.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-FASH-008-UNI-41",
                new
                {
                    color = "Pastel",
                    theme = "Unicorn",
                    type = "Clogs",
                    size = "41"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-008-UNI-41", "Color", "Pastel", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-008-UNI-41", "Theme", "Unicorn", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-008-UNI-41", "Type", "Clogs", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-008-UNI-41", "Size", "41", 4, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-FASH-008-FLAMINGO", "Crocs Flamingo Dreams Clogs",
                "Flamingo themed Crocs", 1, "piece", 44.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-FASH-008-FLAMINGO",
                new
                {
                    color = "Pink",
                    theme = "Flamingo",
                    type = "Clogs",
                    material = "EVA"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-008-FLAMINGO", "Color", "Pink", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-008-FLAMINGO", "Theme", "Flamingo", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-008-FLAMINGO", "Type", "Clogs", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-008-FLAMINGO", "Material", "EVA", 4, now));
            skuId++;

            // Product 51: Puma Crossbody Bag - 4 SKUs
            skus.Add(CreateSku(skuId, "SKU-FASH-009-BK", "Puma Crossbody Bag Black Small",
                "Black Puma crossbody bag", 1, "piece", 34.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-FASH-009-BK",
                new
                {
                    color = "Black",
                    brand = "Puma",
                    type = "Crossbody",
                    size = "Small"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-009-BK", "Color", "Black", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-009-BK", "Brand", "Puma", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-009-BK", "Type", "Crossbody", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-009-BK", "Size", "Small", 4, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-FASH-009-RED", "Puma Crossbody Bag Red Small",
                "Red Puma crossbody bag", 1, "piece", 34.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-FASH-009-RED",
                new
                {
                    color = "Red",
                    brand = "Puma",
                    type = "Crossbody",
                    size = "Small"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-009-RED", "Color", "Red", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-009-RED", "Brand", "Puma", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-009-RED", "Type", "Crossbody", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-009-RED", "Size", "Small", 4, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-FASH-009-NAVY", "Puma Crossbody Bag Navy Small",
                "Navy Puma crossbody bag", 1, "piece", 34.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-FASH-009-NAVY",
                new
                {
                    color = "Navy",
                    brand = "Puma",
                    type = "Crossbody",
                    size = "Small"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-009-NAVY", "Color", "Navy", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-009-NAVY", "Brand", "Puma", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-009-NAVY", "Type", "Crossbody", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-009-NAVY", "Size", "Small", 4, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-FASH-009-MEDIUM", "Puma Crossbody Bag Black Medium",
                "Black Puma crossbody bag medium", 1, "piece", 39.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-FASH-009-MEDIUM",
                new
                {
                    color = "Black",
                    brand = "Puma",
                    type = "Crossbody",
                    size = "Medium"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-009-MEDIUM", "Color", "Black", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-009-MEDIUM", "Brand", "Puma", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-009-MEDIUM", "Type", "Crossbody", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-009-MEDIUM", "Size", "Medium", 4, now));
            skuId++;

            // Product 52: Yumi Sunny Yellow City Backpack - 4 SKUs
            skus.Add(CreateSku(skuId, "SKU-FASH-010-YL", "Yumi Sunny Yellow City Backpack 20L",
                "Yellow city backpack", 1, "piece", 32.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-FASH-010-YL",
                new
                {
                    color = "Yellow",
                    brand = "Yumi",
                    type = "City Backpack",
                    capacity = "20L"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-010-YL", "Color", "Yellow", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-010-YL", "Brand", "Yumi", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-010-YL", "Type", "City Backpack", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-010-YL", "Capacity", "20L", 4, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-FASH-010-PINK", "Yumi Sunny Pink City Backpack 20L",
                "Pink city backpack", 1, "piece", 32.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-FASH-010-PINK",
                new
                {
                    color = "Pink",
                    brand = "Yumi",
                    type = "City Backpack",
                    capacity = "20L"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-010-PINK", "Color", "Pink", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-010-PINK", "Brand", "Yumi", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-010-PINK", "Type", "City Backpack", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-010-PINK", "Capacity", "20L", 4, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-FASH-010-MINT", "Yumi Sunny Mint City Backpack 20L",
                "Mint city backpack", 1, "piece", 32.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-FASH-010-MINT",
                new
                {
                    color = "Mint",
                    brand = "Yumi",
                    type = "City Backpack",
                    capacity = "20L"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-010-MINT", "Color", "Mint", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-010-MINT", "Brand", "Yumi", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-010-MINT", "Type", "City Backpack", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-010-MINT", "Capacity", "20L", 4, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-FASH-010-LARGE", "Yumi City Backpack 30L Large Yellow",
                "Large yellow city backpack", 1, "piece", 42.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-FASH-010-LARGE",
                new
                {
                    color = "Yellow",
                    brand = "Yumi",
                    type = "City Backpack",
                    capacity = "30L"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-010-LARGE", "Color", "Yellow", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-010-LARGE", "Brand", "Yumi", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-010-LARGE", "Type", "City Backpack", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-010-LARGE", "Capacity", "30L", 4, now));
            skuId++;

            // Product 53: Guess Black Leather Bag - 4 SKUs
            skus.Add(CreateSku(skuId, "SKU-FASH-011-BK", "Guess Black Leather Bag Woman Premium",
                "Premium black leather handbag", 1, "piece", 59.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-FASH-011-BK",
                new
                {
                    color = "Black",
                    brand = "Guess",
                    material = "Leather",
                    gender = "Women"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-011-BK", "Color", "Black", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-011-BK", "Brand", "Guess", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-011-BK", "Material", "Leather", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-011-BK", "Gender", "Women", 4, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-FASH-011-BROWN", "Guess Brown Leather Bag Woman",
                "Brown leather handbag", 1, "piece", 59.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-FASH-011-BROWN",
                new
                {
                    color = "Brown",
                    brand = "Guess",
                    material = "Leather",
                    gender = "Women"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-011-BROWN", "Color", "Brown", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-011-BROWN", "Brand", "Guess", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-011-BROWN", "Material", "Leather", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-011-BROWN", "Gender", "Women", 4, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-FASH-011-BEIGE", "Guess Beige Leather Bag Woman",
                "Beige leather handbag", 1, "piece", 59.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-FASH-011-BEIGE",
                new
                {
                    color = "Beige",
                    brand = "Guess",
                    material = "Leather",
                    gender = "Women"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-011-BEIGE", "Color", "Beige", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-011-BEIGE", "Brand", "Guess", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-011-BEIGE", "Material", "Leather", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-011-BEIGE", "Gender", "Women", 4, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-FASH-011-RED", "Guess Red Leather Bag Woman",
                "Red leather handbag", 1, "piece", 59.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-FASH-011-RED",
                new
                {
                    color = "Red",
                    brand = "Guess",
                    material = "Leather",
                    gender = "Women"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-011-RED", "Color", "Red", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-011-RED", "Brand", "Guess", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-011-RED", "Material", "Leather", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-011-RED", "Gender", "Women", 4, now));
            skuId++;

            // Product 54: Parfois Woman Flower Backpack - 4 SKUs
            skus.Add(CreateSku(skuId, "SKU-FASH-012-FLR", "Parfois Woman Flower Backpack Canvas",
                "Floral-patterned backpack", 1, "piece", 44.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-FASH-012-FLR",
                new
                {
                    color = "Floral",
                    pattern = "Flowers",
                    gender = "Women",
                    material = "Canvas"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-012-FLR", "Color", "Floral", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-012-FLR", "Pattern", "Flowers", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-012-FLR", "Gender", "Women", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-012-FLR", "Material", "Canvas", 4, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-FASH-012-ROSE", "Parfois Woman Rose Pattern Backpack",
                "Rose-patterned backpack", 1, "piece", 44.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-FASH-012-ROSE",
                new
                {
                    color = "Rose Pink",
                    pattern = "Roses",
                    gender = "Women",
                    material = "Canvas"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-012-ROSE", "Color", "Rose Pink", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-012-ROSE", "Pattern", "Roses", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-012-ROSE", "Gender", "Women", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-012-ROSE", "Material", "Canvas", 4, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-FASH-012-SUNFLOWER", "Parfois Woman Sunflower Backpack",
                "Sunflower-patterned backpack", 1, "piece", 44.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-FASH-012-SUNFLOWER",
                new
                {
                    color = "Yellow",
                    pattern = "Sunflowers",
                    gender = "Women",
                    material = "Canvas"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-012-SUNFLOWER", "Color", "Yellow", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-012-SUNFLOWER", "Pattern", "Sunflowers", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-012-SUNFLOWER", "Gender", "Women", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-012-SUNFLOWER", "Material", "Canvas", 4, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-FASH-012-VINTAGE", "Parfois Woman Vintage Floral Backpack Large",
                "Vintage floral large backpack", 1, "piece", 54.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-FASH-012-VINTAGE",
                new
                {
                    color = "Multi-color",
                    pattern = "Vintage Floral",
                    gender = "Women",
                    material = "Canvas",
                    size = "Large"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-012-VINTAGE", "Color", "Multi-color", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-012-VINTAGE", "Pattern", "Vintage Floral", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-012-VINTAGE", "Gender", "Women", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-FASH-012-VINTAGE", "Material", "Canvas", 4, now));
            skuId++;

            // ==================== SERVICES SKUS (Product IDs 55-57) ====================

            // Product 55: UPS Express Shipping - 4 SKUs (SERVICES)
            skus.Add(CreateSku(skuId, "SKU-SERV-001-EXP", "UPS Express Shipping Service 1-2 Days",
                "Fast express shipping service", 1, "service", 15.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-SERV-001-EXP",
                new
                {
                    type = "Shipping",
                    speed = "Express",
                    deliveryTime = "1-2 days",
                    coverage = "Nationwide"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-SERV-001-EXP", "Type", "Shipping", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-SERV-001-EXP", "Speed", "Express", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-SERV-001-EXP", "Delivery Time", "1-2 days", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-SERV-001-EXP", "Coverage", "Nationwide", 4, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-SERV-001-STANDARD", "UPS Standard Shipping Service 3-5 Days",
                "Standard shipping service", 1, "service", 9.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-SERV-001-STANDARD",
                new
                {
                    type = "Shipping",
                    speed = "Standard",
                    deliveryTime = "3-5 days",
                    coverage = "Nationwide"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-SERV-001-STANDARD", "Type", "Shipping", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-SERV-001-STANDARD", "Speed", "Standard", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-SERV-001-STANDARD", "Delivery Time", "3-5 days", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-SERV-001-STANDARD", "Coverage", "Nationwide", 4, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-SERV-001-OVERNIGHT", "UPS Overnight Shipping Service Next Day",
                "Overnight express shipping", 1, "service", 24.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-SERV-001-OVERNIGHT",
                new
                {
                    type = "Shipping",
                    speed = "Overnight",
                    deliveryTime = "Next Day",
                    coverage = "Nationwide"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-SERV-001-OVERNIGHT", "Type", "Shipping", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-SERV-001-OVERNIGHT", "Speed", "Overnight", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-SERV-001-OVERNIGHT", "Delivery Time", "Next Day", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-SERV-001-OVERNIGHT", "Coverage", "Nationwide", 4, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-SERV-001-INTL", "UPS International Shipping Service",
                "International express shipping", 1, "service", 34.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-SERV-001-INTL",
                new
                {
                    type = "Shipping",
                    speed = "International Express",
                    deliveryTime = "5-10 days",
                    coverage = "International"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-SERV-001-INTL", "Type", "Shipping", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-SERV-001-INTL", "Speed", "International Express", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-SERV-001-INTL", "Delivery Time", "5-10 days", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-SERV-001-INTL", "Coverage", "International", 4, now));
            skuId++;

            // Product 56: Gift Cards Loyalty Program - 4 SKUs
            skus.Add(CreateSku(skuId, "SKU-SERV-002-25", "Gift Card $25 Loyalty Program",
                "Gift card $25 denomination", 1, "service", 25.00m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-SERV-002-25",
                new
                {
                    type = "Gift Card",
                    denomination = "$25",
                    validity = "12 months",
                    redeemable = true
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-SERV-002-25", "Type", "Gift Card", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-SERV-002-25", "Denomination", "$25", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-SERV-002-25", "Validity", "12 months", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-SERV-002-25", "Redeemable", "Yes", 4, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-SERV-002-50", "Gift Card $50 Loyalty Program",
                "Gift card $50 denomination", 1, "service", 50.00m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-SERV-002-50",
                new
                {
                    type = "Gift Card",
                    denomination = "$50",
                    validity = "12 months",
                    redeemable = true
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-SERV-002-50", "Type", "Gift Card", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-SERV-002-50", "Denomination", "$50", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-SERV-002-50", "Validity", "12 months", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-SERV-002-50", "Redeemable", "Yes", 4, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-SERV-002-100", "Gift Card $100 Loyalty Program",
                "Gift card $100 denomination", 1, "service", 100.00m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-SERV-002-100",
                new
                {
                    type = "Gift Card",
                    denomination = "$100",
                    validity = "12 months",
                    redeemable = true
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-SERV-002-100", "Type", "Gift Card", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-SERV-002-100", "Denomination", "$100", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-SERV-002-100", "Validity", "12 months", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-SERV-002-100", "Redeemable", "Yes", 4, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-SERV-002-200", "Gift Card $200 Loyalty Program Premium",
                "Gift card $200 denomination premium", 1, "service", 200.00m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-SERV-002-200",
                new
                {
                    type = "Gift Card Premium",
                    denomination = "$200",
                    validity = "24 months",
                    redeemable = true
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-SERV-002-200", "Type", "Gift Card Premium", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-SERV-002-200", "Denomination", "$200", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-SERV-002-200", "Validity", "24 months", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-SERV-002-200", "Redeemable", "Yes", 4, now));
            skuId++;

            // Product 57: Sustainable Packaging Service - 4 SKUs
            skus.Add(CreateSku(skuId, "SKU-SERV-003-PKG", "Sustainable Packaging Eco-Friendly Service",
                "Eco-friendly packaging and delivery", 1, "service", 8.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-SERV-003-PKG",
                new
                {
                    type = "Packaging",
                    material = "Eco-friendly",
                    recyclable = true,
                    carbonNeutral = true
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-SERV-003-PKG", "Type", "Packaging", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-SERV-003-PKG", "Material", "Eco-friendly", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-SERV-003-PKG", "Recyclable", "Yes", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-SERV-003-PKG", "Carbon Neutral", "Yes", 4, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-SERV-003-PREMIUM", "Premium Sustainable Packaging Service",
                "Premium eco-friendly packaging with gift wrap", 1, "service", 12.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-SERV-003-PREMIUM",
                new
                {
                    type = "Premium Packaging",
                    material = "Eco-friendly Premium",
                    recyclable = true,
                    features = "Gift Wrap, Tissue Paper"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-SERV-003-PREMIUM", "Type", "Premium Packaging", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-SERV-003-PREMIUM", "Material", "Eco-friendly Premium", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-SERV-003-PREMIUM", "Recyclable", "Yes", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-SERV-003-PREMIUM", "Features", "Gift Wrap, Tissue Paper", 4, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-SERV-003-BUSINESS", "Business Sustainable Packaging Bulk Service",
                "Bulk eco-friendly packaging for business", 1, "service", 6.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-SERV-003-BUSINESS",
                new
                {
                    type = "Bulk Packaging",
                    material = "Eco-friendly",
                    recyclable = true,
                    minOrder = "100 units"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-SERV-003-BUSINESS", "Type", "Bulk Packaging", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-SERV-003-BUSINESS", "Material", "Eco-friendly", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-SERV-003-BUSINESS", "Recyclable", "Yes", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-SERV-003-BUSINESS", "Minimum Order", "100 units", 4, now));
            skuId++;

            skus.Add(CreateSku(skuId, "SKU-SERV-003-DELUXE", "Deluxe Sustainable Packaging Service",
                "Deluxe eco-friendly packaging with custom branding", 1, "service", 19.99m, now));
            skuAttrs.Add(CreateSkuAttr("SKU-SERV-003-DELUXE",
                new
                {
                    type = "Deluxe Packaging",
                    material = "Premium Eco-friendly",
                    recyclable = true,
                    features = "Custom Branding, Cushioning, Gift Wrap"
                }, now));
            skuSpecs.Add(CreateSkuSpec("SKU-SERV-003-DELUXE", "Type", "Deluxe Packaging", 1, now));
            skuSpecs.Add(CreateSkuSpec("SKU-SERV-003-DELUXE", "Material", "Premium Eco-friendly", 2, now));
            skuSpecs.Add(CreateSkuSpec("SKU-SERV-003-DELUXE", "Recyclable", "Yes", 3, now));
            skuSpecs.Add(CreateSkuSpec("SKU-SERV-003-DELUXE", "Features", "Custom Branding, Cushioning, Gift Wrap", 4, now));
            skuId++;


            // Add all to context
            await context.Skus.AddRangeAsync(skus);
            await context.SkuAttrs.AddRangeAsync(skuAttrs);
            await context.SkuSpecs.AddRangeAsync(skuSpecs);
            await context.SaveChangesAsync();
        }

        private static Sku CreateSku(long id, string skuNo, string skuName, string desc, byte status, string uom, decimal price, DateTime now)
        {
            return new Sku
            {
                Id = id,
                SkuNo = skuNo,
                SkuName = skuName,
                SkuDescription = desc,
                Status = status,
                Uom = uom,
                SkuPrice = price,
                Sort = (int)id,
                CreatedAt = now,
                UpdatedAt = now
            };
        }

        private static SkuAttr CreateSkuAttr(string skuNo, object attrs, DateTime now)
        {
            return new SkuAttr
            {
                SkuNo = skuNo,
                SkuAttrs = SerializeAttributes(attrs),
                CreatedAt = now,
                UpdatedAt = now
            };
        }

        private static SkuSpec CreateSkuSpec(string skuNo, string specName, string specValue, int sort, DateTime now)
        {
            return new SkuSpec
            {
                SkuNo = skuNo,
                SpecName = specName,
                SpecValue = specValue,
                Sort = sort,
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
                    PropertyNamingPolicy = null,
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
