using ShopDev.Domain.Entities;

namespace ShopDev.Persistence.Seeders
{
    /// <summary>
    /// Seeds Location data
    /// Defines warehouse, storage, and distribution locations for products
    /// Total: 12 locations across major regions in Asia-Pacific
    /// </summary>
    public static class LocationSeeder
    {
        public static async Task SeedLocationsAsync(AppDbContext context)
        {
            // Check if locations already exist
            if (context.Locations.Any())
                return;

            var now = DateTime.UtcNow;
            var locations = new List<Location>();

            // ==================== VIETNAM LOCATIONS (Main Base) ====================

            // Location 1: Hanoi Distribution Center
            locations.Add(new Location
            {
                Id = 1,
                Name = "Hanoi Distribution Center",
                Slug = "hanoi-dc",
                Country = "Vietnam",
                State = "Hanoi",
                City = "Hanoi",
                Address = "123 Nguyen Hue Boulevard, Hoang Dieu Ward, Hanoi",
                Lat = 21.0285m,
                Lng = 105.8542m,
                IsActive = true,
                CreatedAt = now,
                UpdatedAt = now
            });

            // Location 2: Ho Chi Minh Central Warehouse
            locations.Add(new Location
            {
                Id = 2,
                Name = "Ho Chi Minh Central Warehouse",
                Slug = "hcm-warehouse",
                Country = "Vietnam",
                State = "Ho Chi Minh City",
                City = "Ho Chi Minh City",
                Address = "456 Nguyen Hue Street, District 1, Ho Chi Minh City",
                Lat = 10.7769m,
                Lng = 106.6966m,
                IsActive = true,
                CreatedAt = now,
                UpdatedAt = now
            });

            // Location 3: Da Nang Regional Center
            locations.Add(new Location
            {
                Id = 3,
                Name = "Da Nang Regional Center",
                Slug = "danang-rc",
                Country = "Vietnam",
                State = "Da Nang",
                City = "Da Nang",
                Address = "789 Tran Phu Street, Hai Chau District, Da Nang",
                Lat = 16.0471m,
                Lng = 108.2068m,
                IsActive = true,
                CreatedAt = now,
                UpdatedAt = now
            });

            // Location 4: Can Tho Branch Warehouse
            locations.Add(new Location
            {
                Id = 4,
                Name = "Can Tho Branch Warehouse",
                Slug = "cantho-branch",
                Country = "Vietnam",
                State = "Can Tho",
                City = "Can Tho",
                Address = "321 Hai Ba Trung Street, Can Tho City",
                Lat = 10.0347m,
                Lng = 105.7886m,
                IsActive = true,
                CreatedAt = now,
                UpdatedAt = now
            });

            // ==================== SOUTHEAST ASIA REGIONAL HUBS ====================

            // Location 5: Bangkok Regional Hub
            locations.Add(new Location
            {
                Id = 5,
                Name = "Bangkok Regional Hub",
                Slug = "bangkok-hub",
                Country = "Thailand",
                State = "Bangkok",
                City = "Bangkok",
                Address = "654 Rama IV Road, Silom Subdistrict, Bangkok",
                Lat = 13.7563m,
                Lng = 100.5018m,
                IsActive = true,
                CreatedAt = now,
                UpdatedAt = now
            });

            // Location 6: Singapore Distribution Center
            locations.Add(new Location
            {
                Id = 6,
                Name = "Singapore Distribution Hub",
                Slug = "singapore-hub",
                Country = "Singapore",
                State = "Singapore",
                City = "Singapore",
                Address = "987 Changi Airport Road, Singapore 918101",
                Lat = 1.3521m,
                Lng = 103.8198m,
                IsActive = true,
                CreatedAt = now,
                UpdatedAt = now
            });

            // Location 7: Manila Logistics Center
            locations.Add(new Location
            {
                Id = 7,
                Name = "Manila Logistics Center",
                Slug = "manila-lc",
                Country = "Philippines",
                State = "Metro Manila",
                City = "Manila",
                Address = "159 EDSA Avenue, Makati City, Metro Manila",
                Lat = 14.5995m,
                Lng = 120.9842m,
                IsActive = true,
                CreatedAt = now,
                UpdatedAt = now
            });

            // Location 8: Jakarta Warehouse
            locations.Add(new Location
            {
                Id = 8,
                Name = "Jakarta Central Warehouse",
                Slug = "jakarta-warehouse",
                Country = "Indonesia",
                State = "Jakarta",
                City = "Jakarta",
                Address = "753 Jalan Sudirman, Jakarta Pusat 12190",
                Lat = -6.2088m,
                Lng = 106.8456m,
                IsActive = true,
                CreatedAt = now,
                UpdatedAt = now
            });

            // ==================== GREATER ASIA LOCATIONS ====================

            // Location 9: Hong Kong Distribution Center
            locations.Add(new Location
            {
                Id = 9,
                Name = "Hong Kong Distribution Center",
                Slug = "hongkong-dc",
                Country = "Hong Kong",
                State = "Hong Kong",
                City = "Hong Kong",
                Address = "852 Nathan Road, Kowloon, Hong Kong",
                Lat = 22.2793m,
                Lng = 114.1633m,
                IsActive = true,
                CreatedAt = now,
                UpdatedAt = now
            });

            // Location 10: Shanghai Logistics Hub
            locations.Add(new Location
            {
                Id = 10,
                Name = "Shanghai Logistics Hub",
                Slug = "shanghai-hub",
                Country = "China",
                State = "Shanghai",
                City = "Shanghai",
                Address = "456 Lujiazui Road, Pudong District, Shanghai",
                Lat = 31.2304m,
                Lng = 121.4737m,
                IsActive = true,
                CreatedAt = now,
                UpdatedAt = now
            });

            // Location 11: Tokyo Distribution Network
            locations.Add(new Location
            {
                Id = 11,
                Name = "Tokyo Distribution Network",
                Slug = "tokyo-dn",
                Country = "Japan",
                State = "Tokyo",
                City = "Tokyo",
                Address = "123-456 Chiyoda Ward, Tokyo 100-0001",
                Lat = 35.6762m,
                Lng = 139.6503m,
                IsActive = true,
                CreatedAt = now,
                UpdatedAt = now
            });

            // Location 12: Sydney Regional Center
            locations.Add(new Location
            {
                Id = 12,
                Name = "Sydney Regional Center",
                Slug = "sydney-rc",
                Country = "Australia",
                State = "New South Wales",
                City = "Sydney",
                Address = "567 George Street, Sydney NSW 2000",
                Lat = -33.8688m,
                Lng = 151.2093m,
                IsActive = true,
                CreatedAt = now,
                UpdatedAt = now
            });

            // Add all to context
            await context.Locations.AddRangeAsync(locations);
            await context.SaveChangesAsync();
        }
    }
}
