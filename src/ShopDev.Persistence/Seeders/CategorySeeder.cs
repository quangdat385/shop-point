using ShopDev.Domain.Entities;

namespace ShopDev.Persistence.Seeders
{
    public static class CategorySeeder
    {
        public static async Task SeedCategoriesAsync(AppDbContext context)
        {
            // Check if categories already exist
            if (context.Categories.Any())
                return;

            var now = DateTime.UtcNow;

            // ==================== ROOT CATEGORIES ====================
            var electronics = new Category
            {
                Name = "Electronics",
                Slug = "electronics",
                Description = "Electronic devices, gadgets, and computing equipment",
                ParentId = null,
                IsActive = true,
                Sort = 1,
                CreatedAt = now,
                UpdatedAt = now
            };

            var fashion = new Category
            {
                Name = "Fashion",
                Slug = "fashion",
                Description = "Clothing, shoes, and fashion accessories",
                ParentId = null,
                IsActive = true,
                Sort = 2,
                CreatedAt = now,
                UpdatedAt = now
            };

            var food = new Category
            {
                Name = "Food & Beverages",
                Slug = "food",
                Description = "Food items, beverages, and snacks",
                ParentId = null,
                IsActive = true,
                Sort = 3,
                CreatedAt = now,
                UpdatedAt = now
            };

            var services = new Category
            {
                Name = "Services",
                Slug = "services",
                Description = "Shipping, delivery, and special services",
                ParentId = null,
                IsActive = true,
                Sort = 4,
                CreatedAt = now,
                UpdatedAt = now
            };

            // Add root categories first
            await context.Categories.AddRangeAsync(electronics, fashion, food, services);
            await context.SaveChangesAsync();

            // Get IDs of root categories (they are now saved)
            var electronicsId = electronics.Id;
            var fashionId = fashion.Id;
            var foodId = food.Id;
            var servicesId = services.Id;

            // ==================== ELECTRONICS SUBCATEGORIES ====================
            var electronicsSubcategories = new List<Category>
            {
                new Category
                {
                    Name = "Computing",
                    Slug = "electronics-computing",
                    Description = "Computers, laptops, and computing peripherals",
                    ParentId = electronicsId,
                    IsActive = true,
                    Sort = 1,
                    CreatedAt = now,
                    UpdatedAt = now
                },
                new Category
                {
                    Name = "Gaming",
                    Slug = "electronics-gaming",
                    Description = "Gaming consoles, PCs, and gaming peripherals",
                    ParentId = electronicsId,
                    IsActive = true,
                    Sort = 2,
                    CreatedAt = now,
                    UpdatedAt = now
                },
                new Category
                {
                    Name = "Mobile Devices",
                    Slug = "electronics-mobile",
                    Description = "Smartphones, tablets, and mobile accessories",
                    ParentId = electronicsId,
                    IsActive = true,
                    Sort = 3,
                    CreatedAt = now,
                    UpdatedAt = now
                },
                new Category
                {
                    Name = "Wearables",
                    Slug = "electronics-wearables",
                    Description = "Smartwatches, fitness trackers, and VR headsets",
                    ParentId = electronicsId,
                    IsActive = true,
                    Sort = 4,
                    CreatedAt = now,
                    UpdatedAt = now
                },
                new Category
                {
                    Name = "Audio & Video",
                    Slug = "electronics-audio-video",
                    Description = "Speakers, headphones, monitors, and displays",
                    ParentId = electronicsId,
                    IsActive = true,
                    Sort = 5,
                    CreatedAt = now,
                    UpdatedAt = now
                }
            };

            // ==================== FASHION SUBCATEGORIES ====================
            var fashionSubcategories = new List<Category>
            {
                new Category
                {
                    Name = "Clothing",
                    Slug = "fashion-clothing",
                    Description = "Tops, bottoms, dresses, and outerwear",
                    ParentId = fashionId,
                    IsActive = true,
                    Sort = 1,
                    CreatedAt = now,
                    UpdatedAt = now
                },
                new Category
                {
                    Name = "Footwear",
                    Slug = "fashion-footwear",
                    Description = "Shoes, sneakers, sandals, and boots",
                    ParentId = fashionId,
                    IsActive = true,
                    Sort = 2,
                    CreatedAt = now,
                    UpdatedAt = now
                },
                new Category
                {
                    Name = "Accessories",
                    Slug = "fashion-accessories",
                    Description = "Bags, belts, hats, and jewelry",
                    ParentId = fashionId,
                    IsActive = true,
                    Sort = 3,
                    CreatedAt = now,
                    UpdatedAt = now
                },
                new Category
                {
                    Name = "Watches & Jewelry",
                    Slug = "fashion-watches-jewelry",
                    Description = "Watches, rings, necklaces, and bracelets",
                    ParentId = fashionId,
                    IsActive = true,
                    Sort = 4,
                    CreatedAt = now,
                    UpdatedAt = now
                }
            };

            // ==================== FOOD & BEVERAGES SUBCATEGORIES ====================
            var foodSubcategories = new List<Category>
            {
                new Category
                {
                    Name = "Beverages",
                    Slug = "food-beverages",
                    Description = "Coffee, tea, energy drinks, and soft drinks",
                    ParentId = foodId,
                    IsActive = true,
                    Sort = 1,
                    CreatedAt = now,
                    UpdatedAt = now
                },
                new Category
                {
                    Name = "Snacks & Candy",
                    Slug = "food-snacks",
                    Description = "Candy, chocolate, and packaged snacks",
                    ParentId = foodId,
                    IsActive = true,
                    Sort = 2,
                    CreatedAt = now,
                    UpdatedAt = now
                },
                new Category
                {
                    Name = "Pantry & Staples",
                    Slug = "food-pantry",
                    Description = "Staple foods, grains, and cooking ingredients",
                    ParentId = foodId,
                    IsActive = true,
                    Sort = 3,
                    CreatedAt = now,
                    UpdatedAt = now
                },
                new Category
                {
                    Name = "Organic & Health",
                    Slug = "food-organic",
                    Description = "Organic foods, health supplements, and natural products",
                    ParentId = foodId,
                    IsActive = true,
                    Sort = 4,
                    CreatedAt = now,
                    UpdatedAt = now
                }
            };

            // ==================== SERVICES SUBCATEGORIES ====================
            var servicesSubcategories = new List<Category>
            {
                new Category
                {
                    Name = "Shipping & Delivery",
                    Slug = "services-shipping",
                    Description = "Express shipping and delivery options",
                    ParentId = servicesId,
                    IsActive = true,
                    Sort = 1,
                    CreatedAt = now,
                    UpdatedAt = now
                },
                new Category
                {
                    Name = "Gift Services",
                    Slug = "services-gifts",
                    Description = "Gift cards, loyalty programs, and special offers",
                    ParentId = servicesId,
                    IsActive = true,
                    Sort = 2,
                    CreatedAt = now,
                    UpdatedAt = now
                },
                new Category
                {
                    Name = "Installation & Support",
                    Slug = "services-support",
                    Description = "Installation services and technical support",
                    ParentId = servicesId,
                    IsActive = true,
                    Sort = 3,
                    CreatedAt = now,
                    UpdatedAt = now
                },
                new Category
                {
                    Name = "Packaging",
                    Slug = "services-packaging",
                    Description = "Sustainable packaging and eco-friendly options",
                    ParentId = servicesId,
                    IsActive = true,
                    Sort = 4,
                    CreatedAt = now,
                    UpdatedAt = now
                }
            };

            // ==================== ADD ALL SUBCATEGORIES ====================
            var allSubcategories = new List<Category>();
            allSubcategories.AddRange(electronicsSubcategories);
            allSubcategories.AddRange(fashionSubcategories);
            allSubcategories.AddRange(foodSubcategories);
            allSubcategories.AddRange(servicesSubcategories);

            await context.Categories.AddRangeAsync(allSubcategories);
            await context.SaveChangesAsync();
        }
    }
}
