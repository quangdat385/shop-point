using ShopDev.Domain.Entities;

namespace ShopDev.Persistence.Seeders
{
    /// <summary>
    /// Seeds ProductSku association data
    /// Maps products (by ProductId) to their SKUs (by SkuId)
    /// Total: 57 products × 4 SKUs each = 228 product-SKU relationships
    /// </summary>
    public static class ProductSkuSeeder
    {
        public static async Task SeedProductSkusAsync(AppDbContext context)
        {
            // Check if product-SKU associations already exist
            if (context.ProductSkus.Any())
                return;

            var productSkus = new List<ProductSku>();

            // ==================== ELECTRONICS (Products 1-24) ====================
            
            // Product 1: Oculus Quest 2 (ProductId 1) -> SKUs 1-4
            productSkus.Add(new ProductSku { ProductId = 1, SkuId = 1 });
            productSkus.Add(new ProductSku { ProductId = 1, SkuId = 2 });
            productSkus.Add(new ProductSku { ProductId = 1, SkuId = 3 });
            productSkus.Add(new ProductSku { ProductId = 1, SkuId = 4 });

            // Product 2: Nintendo Switch (ProductId 2) -> SKUs 5-8
            productSkus.Add(new ProductSku { ProductId = 2, SkuId = 5 });
            productSkus.Add(new ProductSku { ProductId = 2, SkuId = 6 });
            productSkus.Add(new ProductSku { ProductId = 2, SkuId = 7 });
            productSkus.Add(new ProductSku { ProductId = 2, SkuId = 8 });

            // Product 3: Xiaomi WiFi Repeater (ProductId 3) -> SKUs 9-12
            productSkus.Add(new ProductSku { ProductId = 3, SkuId = 9 });
            productSkus.Add(new ProductSku { ProductId = 3, SkuId = 10 });
            productSkus.Add(new ProductSku { ProductId = 3, SkuId = 11 });
            productSkus.Add(new ProductSku { ProductId = 3, SkuId = 12 });

            // Product 4: AMD Ryzen 7 (ProductId 4) -> SKUs 13-16
            productSkus.Add(new ProductSku { ProductId = 4, SkuId = 13 });
            productSkus.Add(new ProductSku { ProductId = 4, SkuId = 14 });
            productSkus.Add(new ProductSku { ProductId = 4, SkuId = 15 });
            productSkus.Add(new ProductSku { ProductId = 4, SkuId = 16 });

            // Product 5: Aorus Radeon GPU (ProductId 5) -> SKUs 17-20
            productSkus.Add(new ProductSku { ProductId = 5, SkuId = 17 });
            productSkus.Add(new ProductSku { ProductId = 5, SkuId = 18 });
            productSkus.Add(new ProductSku { ProductId = 5, SkuId = 19 });
            productSkus.Add(new ProductSku { ProductId = 5, SkuId = 20 });

            // Product 6: Xbox Series X (ProductId 6) -> SKUs 21-24
            productSkus.Add(new ProductSku { ProductId = 6, SkuId = 21 });
            productSkus.Add(new ProductSku { ProductId = 6, SkuId = 22 });
            productSkus.Add(new ProductSku { ProductId = 6, SkuId = 23 });
            productSkus.Add(new ProductSku { ProductId = 6, SkuId = 24 });

            // Product 7: Logi Keyboard (ProductId 7) -> SKUs 25-28
            productSkus.Add(new ProductSku { ProductId = 7, SkuId = 25 });
            productSkus.Add(new ProductSku { ProductId = 7, SkuId = 26 });
            productSkus.Add(new ProductSku { ProductId = 7, SkuId = 27 });
            productSkus.Add(new ProductSku { ProductId = 7, SkuId = 28 });

            // Product 8: ARTLINE Overlord (ProductId 8) -> SKUs 29-32
            productSkus.Add(new ProductSku { ProductId = 8, SkuId = 29 });
            productSkus.Add(new ProductSku { ProductId = 8, SkuId = 30 });
            productSkus.Add(new ProductSku { ProductId = 8, SkuId = 31 });
            productSkus.Add(new ProductSku { ProductId = 8, SkuId = 32 });

            // Product 9: ARTLINE Samurai (ProductId 9) -> SKUs 33-36
            productSkus.Add(new ProductSku { ProductId = 9, SkuId = 33 });
            productSkus.Add(new ProductSku { ProductId = 9, SkuId = 34 });
            productSkus.Add(new ProductSku { ProductId = 9, SkuId = 35 });
            productSkus.Add(new ProductSku { ProductId = 9, SkuId = 36 });

            // Product 10: PlayStation 5 (ProductId 10) -> SKUs 37-40
            productSkus.Add(new ProductSku { ProductId = 10, SkuId = 37 });
            productSkus.Add(new ProductSku { ProductId = 10, SkuId = 38 });
            productSkus.Add(new ProductSku { ProductId = 10, SkuId = 39 });
            productSkus.Add(new ProductSku { ProductId = 10, SkuId = 40 });

            // Product 11: SteamDeck (ProductId 11) -> SKUs 41-44
            productSkus.Add(new ProductSku { ProductId = 11, SkuId = 41 });
            productSkus.Add(new ProductSku { ProductId = 11, SkuId = 42 });
            productSkus.Add(new ProductSku { ProductId = 11, SkuId = 43 });
            productSkus.Add(new ProductSku { ProductId = 11, SkuId = 44 });

            // Product 12: A4 Naraka Keyboard (ProductId 12) -> SKUs 45-48
            productSkus.Add(new ProductSku { ProductId = 12, SkuId = 45 });
            productSkus.Add(new ProductSku { ProductId = 12, SkuId = 46 });
            productSkus.Add(new ProductSku { ProductId = 12, SkuId = 47 });
            productSkus.Add(new ProductSku { ProductId = 12, SkuId = 48 });

            // Product 13: Triple Camera (ProductId 13) -> SKUs 49-52
            productSkus.Add(new ProductSku { ProductId = 13, SkuId = 49 });
            productSkus.Add(new ProductSku { ProductId = 13, SkuId = 50 });
            productSkus.Add(new ProductSku { ProductId = 13, SkuId = 51 });
            productSkus.Add(new ProductSku { ProductId = 13, SkuId = 52 });

            // Product 14: iPhone 13 Pro Max (ProductId 14) -> SKUs 53-56
            productSkus.Add(new ProductSku { ProductId = 14, SkuId = 53 });
            productSkus.Add(new ProductSku { ProductId = 14, SkuId = 54 });
            productSkus.Add(new ProductSku { ProductId = 14, SkuId = 55 });
            productSkus.Add(new ProductSku { ProductId = 14, SkuId = 56 });

            // Product 15: Reference Speakers (ProductId 15) -> SKUs 57-60
            productSkus.Add(new ProductSku { ProductId = 15, SkuId = 57 });
            productSkus.Add(new ProductSku { ProductId = 15, SkuId = 58 });
            productSkus.Add(new ProductSku { ProductId = 15, SkuId = 59 });
            productSkus.Add(new ProductSku { ProductId = 15, SkuId = 60 });

            // Product 16: ELITE Liquid Cooler (ProductId 16) -> SKUs 61-64
            productSkus.Add(new ProductSku { ProductId = 16, SkuId = 61 });
            productSkus.Add(new ProductSku { ProductId = 16, SkuId = 62 });
            productSkus.Add(new ProductSku { ProductId = 16, SkuId = 63 });
            productSkus.Add(new ProductSku { ProductId = 16, SkuId = 64 });

            // Product 17: Smart Watch (ProductId 17) -> SKUs 65-68
            productSkus.Add(new ProductSku { ProductId = 17, SkuId = 65 });
            productSkus.Add(new ProductSku { ProductId = 17, SkuId = 66 });
            productSkus.Add(new ProductSku { ProductId = 17, SkuId = 67 });
            productSkus.Add(new ProductSku { ProductId = 17, SkuId = 68 });

            // Product 18: iPhone 12 Pro Max (ProductId 18) -> SKUs 69-72
            productSkus.Add(new ProductSku { ProductId = 18, SkuId = 69 });
            productSkus.Add(new ProductSku { ProductId = 18, SkuId = 70 });
            productSkus.Add(new ProductSku { ProductId = 18, SkuId = 71 });
            productSkus.Add(new ProductSku { ProductId = 18, SkuId = 72 });

            // Product 19: iPhone 13 Pro Max Gold (ProductId 19) -> SKUs 73-76
            productSkus.Add(new ProductSku { ProductId = 19, SkuId = 73 });
            productSkus.Add(new ProductSku { ProductId = 19, SkuId = 74 });
            productSkus.Add(new ProductSku { ProductId = 19, SkuId = 75 });
            productSkus.Add(new ProductSku { ProductId = 19, SkuId = 76 });

            // Product 20: HTC VIVE Pro 2 (ProductId 20) -> SKUs 77-80
            productSkus.Add(new ProductSku { ProductId = 20, SkuId = 77 });
            productSkus.Add(new ProductSku { ProductId = 20, SkuId = 78 });
            productSkus.Add(new ProductSku { ProductId = 20, SkuId = 79 });
            productSkus.Add(new ProductSku { ProductId = 20, SkuId = 80 });

            // Product 21: Samsung Odyssey G9 (ProductId 21) -> SKUs 81-84
            productSkus.Add(new ProductSku { ProductId = 21, SkuId = 81 });
            productSkus.Add(new ProductSku { ProductId = 21, SkuId = 82 });
            productSkus.Add(new ProductSku { ProductId = 21, SkuId = 83 });
            productSkus.Add(new ProductSku { ProductId = 21, SkuId = 84 });

            // Product 22: HiPad Max (ProductId 22) -> SKUs 85-88
            productSkus.Add(new ProductSku { ProductId = 22, SkuId = 85 });
            productSkus.Add(new ProductSku { ProductId = 22, SkuId = 86 });
            productSkus.Add(new ProductSku { ProductId = 22, SkuId = 87 });
            productSkus.Add(new ProductSku { ProductId = 22, SkuId = 88 });

            // Product 23: Quadcopter Drone (ProductId 23) -> SKUs 89-92
            productSkus.Add(new ProductSku { ProductId = 23, SkuId = 89 });
            productSkus.Add(new ProductSku { ProductId = 23, SkuId = 90 });
            productSkus.Add(new ProductSku { ProductId = 23, SkuId = 91 });
            productSkus.Add(new ProductSku { ProductId = 23, SkuId = 92 });

            // Product 24: Acer Laptop (ProductId 24) -> SKUs 93-96
            productSkus.Add(new ProductSku { ProductId = 24, SkuId = 93 });
            productSkus.Add(new ProductSku { ProductId = 24, SkuId = 94 });
            productSkus.Add(new ProductSku { ProductId = 24, SkuId = 95 });
            productSkus.Add(new ProductSku { ProductId = 24, SkuId = 96 });

            // ==================== FOOD & BEVERAGES (Products 25-42) ====================

            // Product 25: Egoiste Coffee (ProductId 25) -> SKUs 97-100
            productSkus.Add(new ProductSku { ProductId = 25, SkuId = 97 });
            productSkus.Add(new ProductSku { ProductId = 25, SkuId = 98 });
            productSkus.Add(new ProductSku { ProductId = 25, SkuId = 99 });
            productSkus.Add(new ProductSku { ProductId = 25, SkuId = 100 });

            // Product 26: Coca Cola (ProductId 26) -> SKUs 101-104
            productSkus.Add(new ProductSku { ProductId = 26, SkuId = 101 });
            productSkus.Add(new ProductSku { ProductId = 26, SkuId = 102 });
            productSkus.Add(new ProductSku { ProductId = 26, SkuId = 103 });
            productSkus.Add(new ProductSku { ProductId = 26, SkuId = 104 });

            // Product 27: Spry Gum (ProductId 27) -> SKUs 105-108
            productSkus.Add(new ProductSku { ProductId = 27, SkuId = 105 });
            productSkus.Add(new ProductSku { ProductId = 27, SkuId = 106 });
            productSkus.Add(new ProductSku { ProductId = 27, SkuId = 107 });
            productSkus.Add(new ProductSku { ProductId = 27, SkuId = 108 });

            // Product 28: Monster Energy (ProductId 28) -> SKUs 109-112
            productSkus.Add(new ProductSku { ProductId = 28, SkuId = 109 });
            productSkus.Add(new ProductSku { ProductId = 28, SkuId = 110 });
            productSkus.Add(new ProductSku { ProductId = 28, SkuId = 111 });
            productSkus.Add(new ProductSku { ProductId = 28, SkuId = 112 });

            // Product 29: Evian Water (ProductId 29) -> SKUs 113-116
            productSkus.Add(new ProductSku { ProductId = 29, SkuId = 113 });
            productSkus.Add(new ProductSku { ProductId = 29, SkuId = 114 });
            productSkus.Add(new ProductSku { ProductId = 29, SkuId = 115 });
            productSkus.Add(new ProductSku { ProductId = 29, SkuId = 116 });

            // Product 30: Schweppes (ProductId 30) -> SKUs 117-120
            productSkus.Add(new ProductSku { ProductId = 30, SkuId = 117 });
            productSkus.Add(new ProductSku { ProductId = 30, SkuId = 118 });
            productSkus.Add(new ProductSku { ProductId = 30, SkuId = 119 });
            productSkus.Add(new ProductSku { ProductId = 30, SkuId = 120 });

            // Product 31: Dolce Gusto (ProductId 31) -> SKUs 121-124
            productSkus.Add(new ProductSku { ProductId = 31, SkuId = 121 });
            productSkus.Add(new ProductSku { ProductId = 31, SkuId = 122 });
            productSkus.Add(new ProductSku { ProductId = 31, SkuId = 123 });
            productSkus.Add(new ProductSku { ProductId = 31, SkuId = 124 });

            // Product 32: BeGood Quinoa (ProductId 32) -> SKUs 125-128
            productSkus.Add(new ProductSku { ProductId = 32, SkuId = 125 });
            productSkus.Add(new ProductSku { ProductId = 32, SkuId = 126 });
            productSkus.Add(new ProductSku { ProductId = 32, SkuId = 127 });
            productSkus.Add(new ProductSku { ProductId = 32, SkuId = 128 });

            // Product 33: Nordic Oats (ProductId 33) -> SKUs 129-132
            productSkus.Add(new ProductSku { ProductId = 33, SkuId = 129 });
            productSkus.Add(new ProductSku { ProductId = 33, SkuId = 130 });
            productSkus.Add(new ProductSku { ProductId = 33, SkuId = 131 });
            productSkus.Add(new ProductSku { ProductId = 33, SkuId = 132 });

            // Product 34: Jacobs Coffee (ProductId 34) -> SKUs 133-136
            productSkus.Add(new ProductSku { ProductId = 34, SkuId = 133 });
            productSkus.Add(new ProductSku { ProductId = 34, SkuId = 134 });
            productSkus.Add(new ProductSku { ProductId = 34, SkuId = 135 });
            productSkus.Add(new ProductSku { ProductId = 34, SkuId = 136 });

            // Product 35: Goodwill Olive Oil (ProductId 35) -> SKUs 137-140
            productSkus.Add(new ProductSku { ProductId = 35, SkuId = 137 });
            productSkus.Add(new ProductSku { ProductId = 35, SkuId = 138 });
            productSkus.Add(new ProductSku { ProductId = 35, SkuId = 139 });
            productSkus.Add(new ProductSku { ProductId = 35, SkuId = 140 });

            // Product 36: Pergale Jam (ProductId 36) -> SKUs 141-144
            productSkus.Add(new ProductSku { ProductId = 36, SkuId = 141 });
            productSkus.Add(new ProductSku { ProductId = 36, SkuId = 142 });
            productSkus.Add(new ProductSku { ProductId = 36, SkuId = 143 });
            productSkus.Add(new ProductSku { ProductId = 36, SkuId = 144 });

            // Product 37: Skittles Candy (ProductId 37) -> SKUs 145-148
            productSkus.Add(new ProductSku { ProductId = 37, SkuId = 145 });
            productSkus.Add(new ProductSku { ProductId = 37, SkuId = 146 });
            productSkus.Add(new ProductSku { ProductId = 37, SkuId = 147 });
            productSkus.Add(new ProductSku { ProductId = 37, SkuId = 148 });

            // Product 38: Jelly Beans (ProductId 38) -> SKUs 149-152
            productSkus.Add(new ProductSku { ProductId = 38, SkuId = 149 });
            productSkus.Add(new ProductSku { ProductId = 38, SkuId = 150 });
            productSkus.Add(new ProductSku { ProductId = 38, SkuId = 151 });
            productSkus.Add(new ProductSku { ProductId = 38, SkuId = 152 });

            // Product 39: M&M Chocolate (ProductId 39) -> SKUs 153-156
            productSkus.Add(new ProductSku { ProductId = 39, SkuId = 153 });
            productSkus.Add(new ProductSku { ProductId = 39, SkuId = 154 });
            productSkus.Add(new ProductSku { ProductId = 39, SkuId = 155 });
            productSkus.Add(new ProductSku { ProductId = 39, SkuId = 156 });

            // Product 40: Guylian (ProductId 40) -> SKUs 157-160
            productSkus.Add(new ProductSku { ProductId = 40, SkuId = 157 });
            productSkus.Add(new ProductSku { ProductId = 40, SkuId = 158 });
            productSkus.Add(new ProductSku { ProductId = 40, SkuId = 159 });
            productSkus.Add(new ProductSku { ProductId = 40, SkuId = 160 });

            // Product 41: Chocolat de Napoleon (ProductId 41) -> SKUs 161-164
            productSkus.Add(new ProductSku { ProductId = 41, SkuId = 161 });
            productSkus.Add(new ProductSku { ProductId = 41, SkuId = 162 });
            productSkus.Add(new ProductSku { ProductId = 41, SkuId = 163 });
            productSkus.Add(new ProductSku { ProductId = 41, SkuId = 164 });

            // Product 42: Ferrero Rocher (ProductId 42) -> SKUs 165-168
            productSkus.Add(new ProductSku { ProductId = 42, SkuId = 165 });
            productSkus.Add(new ProductSku { ProductId = 42, SkuId = 166 });
            productSkus.Add(new ProductSku { ProductId = 42, SkuId = 167 });
            productSkus.Add(new ProductSku { ProductId = 42, SkuId = 168 });

            // ==================== FASHION (Products 43-54) ====================

            // Product 43: Levis Backpack (ProductId 43) -> SKUs 169-172
            productSkus.Add(new ProductSku { ProductId = 43, SkuId = 169 });
            productSkus.Add(new ProductSku { ProductId = 43, SkuId = 170 });
            productSkus.Add(new ProductSku { ProductId = 43, SkuId = 171 });
            productSkus.Add(new ProductSku { ProductId = 43, SkuId = 172 });

            // Product 44: SNSY Sandals (ProductId 44) -> SKUs 173-176
            productSkus.Add(new ProductSku { ProductId = 44, SkuId = 173 });
            productSkus.Add(new ProductSku { ProductId = 44, SkuId = 174 });
            productSkus.Add(new ProductSku { ProductId = 44, SkuId = 175 });
            productSkus.Add(new ProductSku { ProductId = 44, SkuId = 176 });

            // Product 45: Levis Hoodie (ProductId 45) -> SKUs 177-180
            productSkus.Add(new ProductSku { ProductId = 45, SkuId = 177 });
            productSkus.Add(new ProductSku { ProductId = 45, SkuId = 178 });
            productSkus.Add(new ProductSku { ProductId = 45, SkuId = 179 });
            productSkus.Add(new ProductSku { ProductId = 45, SkuId = 180 });

            // Product 46: Traum Hat (ProductId 46) -> SKUs 181-184
            productSkus.Add(new ProductSku { ProductId = 46, SkuId = 181 });
            productSkus.Add(new ProductSku { ProductId = 46, SkuId = 182 });
            productSkus.Add(new ProductSku { ProductId = 46, SkuId = 183 });
            productSkus.Add(new ProductSku { ProductId = 46, SkuId = 184 });

            // Product 47: Traum Umbrella (ProductId 47) -> SKUs 185-188
            productSkus.Add(new ProductSku { ProductId = 47, SkuId = 185 });
            productSkus.Add(new ProductSku { ProductId = 47, SkuId = 186 });
            productSkus.Add(new ProductSku { ProductId = 47, SkuId = 187 });
            productSkus.Add(new ProductSku { ProductId = 47, SkuId = 188 });

            // Product 48: Puma Backpack (ProductId 48) -> SKUs 189-192
            productSkus.Add(new ProductSku { ProductId = 48, SkuId = 189 });
            productSkus.Add(new ProductSku { ProductId = 48, SkuId = 190 });
            productSkus.Add(new ProductSku { ProductId = 48, SkuId = 191 });
            productSkus.Add(new ProductSku { ProductId = 48, SkuId = 192 });

            // Product 49: Classic Sneakers (ProductId 49) -> SKUs 193-196
            productSkus.Add(new ProductSku { ProductId = 49, SkuId = 193 });
            productSkus.Add(new ProductSku { ProductId = 49, SkuId = 194 });
            productSkus.Add(new ProductSku { ProductId = 49, SkuId = 195 });
            productSkus.Add(new ProductSku { ProductId = 49, SkuId = 196 });

            // Product 50: Crocs Clogs (ProductId 50) -> SKUs 197-200
            productSkus.Add(new ProductSku { ProductId = 50, SkuId = 197 });
            productSkus.Add(new ProductSku { ProductId = 50, SkuId = 198 });
            productSkus.Add(new ProductSku { ProductId = 50, SkuId = 199 });
            productSkus.Add(new ProductSku { ProductId = 50, SkuId = 200 });

            // Product 51: Puma Crossbody (ProductId 51) -> SKUs 201-204
            productSkus.Add(new ProductSku { ProductId = 51, SkuId = 201 });
            productSkus.Add(new ProductSku { ProductId = 51, SkuId = 202 });
            productSkus.Add(new ProductSku { ProductId = 51, SkuId = 203 });
            productSkus.Add(new ProductSku { ProductId = 51, SkuId = 204 });

            // Product 52: Yumi Backpack (ProductId 52) -> SKUs 205-208
            productSkus.Add(new ProductSku { ProductId = 52, SkuId = 205 });
            productSkus.Add(new ProductSku { ProductId = 52, SkuId = 206 });
            productSkus.Add(new ProductSku { ProductId = 52, SkuId = 207 });
            productSkus.Add(new ProductSku { ProductId = 52, SkuId = 208 });

            // Product 53: Guess Handbag (ProductId 53) -> SKUs 209-212
            productSkus.Add(new ProductSku { ProductId = 53, SkuId = 209 });
            productSkus.Add(new ProductSku { ProductId = 53, SkuId = 210 });
            productSkus.Add(new ProductSku { ProductId = 53, SkuId = 211 });
            productSkus.Add(new ProductSku { ProductId = 53, SkuId = 212 });

            // Product 54: Parfois Backpack (ProductId 54) -> SKUs 213-216
            productSkus.Add(new ProductSku { ProductId = 54, SkuId = 213 });
            productSkus.Add(new ProductSku { ProductId = 54, SkuId = 214 });
            productSkus.Add(new ProductSku { ProductId = 54, SkuId = 215 });
            productSkus.Add(new ProductSku { ProductId = 54, SkuId = 216 });

            // ==================== SERVICES (Products 55-57) ====================

            // Product 55: UPS Shipping (ProductId 55) -> SKUs 217-220
            productSkus.Add(new ProductSku { ProductId = 55, SkuId = 217 });
            productSkus.Add(new ProductSku { ProductId = 55, SkuId = 218 });
            productSkus.Add(new ProductSku { ProductId = 55, SkuId = 219 });
            productSkus.Add(new ProductSku { ProductId = 55, SkuId = 220 });

            // Product 56: Gift Cards (ProductId 56) -> SKUs 221-224
            productSkus.Add(new ProductSku { ProductId = 56, SkuId = 221 });
            productSkus.Add(new ProductSku { ProductId = 56, SkuId = 222 });
            productSkus.Add(new ProductSku { ProductId = 56, SkuId = 223 });
            productSkus.Add(new ProductSku { ProductId = 56, SkuId = 224 });

            // Product 57: Sustainable Packaging (ProductId 57) -> SKUs 225-228
            productSkus.Add(new ProductSku { ProductId = 57, SkuId = 225 });
            productSkus.Add(new ProductSku { ProductId = 57, SkuId = 226 });
            productSkus.Add(new ProductSku { ProductId = 57, SkuId = 227 });
            productSkus.Add(new ProductSku { ProductId = 57, SkuId = 228 });

            // Add all product-SKU associations to context
            await context.ProductSkus.AddRangeAsync(productSkus);
            await context.SaveChangesAsync();
        }
    }
}
