using Microsoft.EntityFrameworkCore;
using ShopDev.Domain.Entities;

namespace ShopDev.Persistence
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

            foreach (var entity in modelBuilder.Model.GetEntityTypes())
            {
                // Table name
                entity.SetTableName(ToSnakeCase(entity.GetTableName() ?? string.Empty));

                // Column names
                foreach (var property in entity.GetProperties())
                {
                    property.SetColumnName(ToSnakeCase(property.Name ?? string.Empty));

                    // ✅ Cấu hình DateTime properties để lưu dạng UTC
                    if (property.ClrType == typeof(DateTime) || property.ClrType == typeof(DateTime?))
                    {
                        property.SetColumnType("datetime(6)"); // MySQL datetime với 6 chữ số microseconds
                    }
                }
            }

            // Hàm chuyển camelCase/PascalCase sang snake_case
            static string ToSnakeCase(string input)
            {
                return string.Concat(
                    input.Select((x, i) =>
                        i > 0 && char.IsUpper(x) ? "_" + x : x.ToString()
                    )
                ).ToLower();
            }
        }

        // ✅ Override SaveChanges để tự động convert DateTime sang UTC
        public override int SaveChanges()
        {
            ConvertDatesToUtc();
            return base.SaveChanges();
        }

        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            ConvertDatesToUtc();
            return await base.SaveChangesAsync(cancellationToken);
        }

        private void ConvertDatesToUtc()
        {
            var entries = ChangeTracker.Entries()
                .Where(e => e.State == EntityState.Added || e.State == EntityState.Modified);

            foreach (var entry in entries)
            {
                foreach (var property in entry.Properties)
                {
                    if (property.Metadata.ClrType == typeof(DateTime))
                    {
                        var value = (DateTime)property.CurrentValue!;
                        if (value.Kind == DateTimeKind.Unspecified || value.Kind == DateTimeKind.Local)
                        {
                            property.CurrentValue = DateTime.SpecifyKind(value, DateTimeKind.Utc);
                        }
                    }
                    else if (property.Metadata.ClrType == typeof(DateTime?))
                    {
                        var value = (DateTime?)property.CurrentValue;
                        if (value.HasValue && (value.Value.Kind == DateTimeKind.Unspecified || value.Value.Kind == DateTimeKind.Local))
                        {
                            property.CurrentValue = DateTime.SpecifyKind(value.Value, DateTimeKind.Utc);
                        }
                    }
                }
            }
        }

        public DbSet<Shop> Shops { get; set; } = null!;
        public DbSet<Store> Stores { get; set; } = null!;
        public DbSet<Brand> Brands { get; set; } = null!;
        public DbSet<ProductSold> ProductSolds { get; set; } = null!;
        public DbSet<Category> Categories { get; set; } = null!;
        public DbSet<Location> Locations { get; set; } = null!;
        public DbSet<ProductCategory> ProductCategories { get; set; } = null!;
        public DbSet<ProductLocation> ProductLocations { get; set; } = null!;
        public DbSet<ProductMedia> ProductMedias { get; set; } = null!;
        public DbSet<ProductSku> ProductSkus { get; set; } = null!;
        public DbSet<ProductDiscount> ProductDiscounts { get; set; } = null!;
        public DbSet<SdProduct> SdProducts { get; set; } = null!;
        public DbSet<SkuInventory> SkuInventories { get; set; } = null!;
        public DbSet<SkuSpec> SkuSpecs { get; set; } = null!;
        public DbSet<SkuAttr> SkuAttrs { get; set; } = null!;
        public DbSet<SkuMedia> SkuMedias { get; set; } = null!;
        public DbSet<Sku> Skus { get; set; } = null!;
        public DbSet<UserVerify> UserVerifies { get; set; } = null!;
        public DbSet<UserBase> UserBases { get; set; } = null!;
        public DbSet<UserInfo> UserInfos { get; set; } = null!;
        public DbSet<UserTwoFactor> UserTwoFactors { get; set; } = null!;
        public DbSet<UserRole> UserRoles { get; set; } = null!;
        public DbSet<UserUserRole> UserUserRoles { get; set; } = null!;
        public DbSet<UserMenu> UserMenus { get; set; } = null!;
        public DbSet<SocketInfo> SocketInfos { get; set; } = null!;
        public DbSet<UserRoleMenu> UserRoleMenus { get; set; } = null!;
        public DbSet<Order> Orders { get; set; } = null!;
        public DbSet<OrderItem> OrderItems { get; set; } = null!;
        public DbSet<Cart> Carts { get; set; } = null!;
        public DbSet<CartItem> CartItems { get; set; } = null!;
        public DbSet<Customer> Customers { get; set; } = null!;
        public DbSet<Address> Addresses { get; set; } = null!;
        public DbSet<ShopManager> ShopManagers { get; set; } = null!;
        public DbSet<Payment> Payments { get; set; } = null!;
        public DbSet<Transaction> Transactions { get; set; } = null!;
        public DbSet<UserSession> UserSessions { get; set; } = null!;
        public DbSet<Permission> Permissions { get; set; } = null!;
        public DbSet<RolePermission> RolePermissions { get; set; } = null!;
        public DbSet<Message> Messages { get; set; } = null!;
        public DbSet<MessageRead> MessageReads { get; set; } = null!;
        public DbSet<Group> Groups { get; set; } = null!;
        public DbSet<GroupUser> GroupUsers { get; set; } = null!;
        public DbSet<Notification> Notifications { get; set; } = null!;
        public DbSet<NotificationRead> NotificationReads { get; set; } = null!;
        public DbSet<UserFriend> UserFriends { get; set; } = null!;
        public DbSet<Discount> Discounts { get; set; } = null!;
        public DbSet<ProductLike> ProductLikes { get; set; } = null!;
        public DbSet<ProductComment> ProductComments { get; set; } = null!;
        public DbSet<ProductRate> ProductRates { get; set; } = null!;
        public DbSet<Inventory> Inventories { get; set; } = null!;
        public DbSet<InvenReservation> InvenReservations { get; set; } = null!;
    }
}
