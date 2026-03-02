using ShopDev.Application.Interfaces;
using ShopDev.Application.Services;
using ShopDev.Infrastructure.Caching;
using ShopDev.Infrastructure.ThirdParty;
using ShopDev.Persistence.Repositories;
using ShopDev.Api.Configuration;

namespace ShopDev.Api.Configuration
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            // Application Services
            services.AddScoped<IUserBaseService, UserBaseService>();
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<IUserSessionService, UserSessionService>();
            services.AddScoped<IAwsSesEmailService, AwsSesEmailService>();
            services.AddScoped<IUserVerifyService, UserVerifyService>();
            services.AddScoped<IUserInfoService, UserInfoService>();
            services.AddScoped<IUserRoleService, UserRoleService>();
            services.AddScoped<IUserMenuService, UserMenuService>();
            services.AddScoped<IUserTwoFactorService, UserTwoFactorService>();
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<ICustomerService, CustomerService>();
            services.AddScoped<IAddressService, AddressService>();
            services.AddScoped<IPermissionService, PermissionService>();
            services.AddScoped<IProductService, ProductService>();
            services.AddScoped<IInventoryService, InventoryService>();
            services.AddScoped<IPaymentService, PaymentService>();
            services.AddScoped<IOrderService, OrderService>();
            services.AddScoped<IShopService, ShopService>();

            // ✅ ConnectionManager as Singleton (for in-memory cache)
            // Uses IServiceProvider to resolve scoped dependencies
            services.AddSingleton<IConnectionManager, ConnectionManager>();

            // Third-party Services
            services.AddScoped<ISendMailConfig, SendMailConfig>();

            return services;
        }

        public static IServiceCollection AddRepositories(this IServiceCollection services)
        {
            services.AddScoped<IUserBaseRepository, UserBaseRepository>();
            services.AddScoped<IUserSessionRepository, UserSessionRepository>();
            services.AddScoped<IUserVerifyRepository, UserVerifyRepository>();
            services.AddScoped<IUserInfoRepository, UserInfoRepositoy>();
            services.AddScoped<IUserRoleRepository, UserRoleRepository>();
            services.AddScoped<IUserMenuRepository, UserMenuRepository>();
            services.AddScoped<IUserTwoFactorRepository, UserTwoFactorRepository>();
            services.AddScoped<ICustomerRepository, CustomerRepository>();
            services.AddScoped<IAddressRepository, AddressRepository>();
            services.AddScoped<IPermissionRepository, PermissionRepository>();
            services.AddScoped<IUserFriendRepository, UserFriendRepository>();
            services.AddScoped<ICategoryRepository, CategoryRepository>();
            services.AddScoped<ISdProductRepository, SdProductRepositoty>();
            services.AddScoped<ISkuRepository, SkuRepository>();
            services.AddScoped<ISkuSpecRepository, SkuSpecRepository>();
            services.AddScoped<ISkuMediaRepository, SkuMediaRepository>();
            services.AddScoped<ISkuInventoryRepository, SkuInventoryRepository>();
            services.AddScoped<ISkuAttrRepository, SkuAttrRepository>();
            services.AddScoped<IDiscountRepository, DiscountRepository>();
            services.AddScoped<ILocationRepository, LocationRepository>();
            services.AddScoped<IProductCategoryRepository, ProductCategoryRepository>();
            services.AddScoped<IProductDiscountRepository, ProductDiscountRepository>();
            services.AddScoped<IProductLocationRepository, ProductLocationRepository>();
            services.AddScoped<IProductMediaRepository, ProductMediaRepository>();
            services.AddScoped<IProductSkuRepository, ProductSkuRepository>();
            services.AddScoped<IProductCommentRepository, ProductCommentRepository>();
            services.AddScoped<IProductRateRepository, ProductRateRepository>();
            services.AddScoped<IProductLikeRepository, ProductLikeRepository>();
            services.AddScoped<IInventoryRepository, InventoryRepository>();
            services.AddScoped<IInvenReservationRepository, InvenReservationRepository>();
            services.AddScoped<IPaymentRepository, PaymentRepository>();
            services.AddScoped<ITransactionRepository, TransactionRepository>();
            services.AddScoped<IOrderRepository, OrderRepository>();
            services.AddScoped<IOrderItemRepository, OrderItemRepository>();
            services.AddScoped<ICartRepository, CartRepository>();
            services.AddScoped<ICartItemRepository, CartItemRepository>();
            services.AddScoped<IShopRepository, ShopRepository>();
            services.AddScoped<IStoreRepository, StoreRepository>();
            services.AddScoped<IShopManagerRepository, ShopManagerRepository>();
            // ✅ Repository as Scoped (normal DbContext lifetime)
            // Will be resolved per-request via IServiceProvider in ConnectionManager
            services.AddScoped<IConnectionManagerRepository, ConnectionManagerRepository>();

            return services;
        }

        public static IServiceCollection AddCachingServices(this IServiceCollection services)
        {
            services.AddMemoryCache();
            services.AddSingleton<ICacheService, MemoryCacheService>();
            services.AddSingleton<IRedisCacheService, RedisCacheService>();

            return services;
        }
    }
}
