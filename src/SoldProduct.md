using ShopDev.Application.Interfaces;
using ShopDev.Application.Models;
using ShopDev.Application.Exceptions;
using ShopDev.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using System.Linq;
using Serilog;

namespace ShopDev.Application.Services
{
    /// <summary>
    /// Service để quản lý các sản phẩm đã bán
    /// Xử lý: thống kê, phân tích, đề xuất sản phẩm hot, tính toán lợi nhuận
    /// </summary>
    public interface ISoldProductService
    {
        // ==================== Statistics ====================
        Task<SoldProductStatisticsResponse> GetSoldProductStatisticsAsync(long shopId, DateTime? startDate, DateTime? endDate, CancellationToken ct = default);
        Task<List<TopSellingProductResponse>> GetTopSellingProductsAsync(long shopId, int limit = 10, CancellationToken ct = default);
        Task<SalesAnalysisResponse> GetSalesAnalysisAsync(long shopId, int monthsBack = 12, CancellationToken ct = default);
        
        // ==================== Inventory Management ====================
        Task<ProductInventoryLevelResponse> CheckInventoryLevelAsync(long productId, CancellationToken ct = default);
        Task<bool> UpdateInventoryAfterSaleAsync(long skuNo, long locationId, int quantitySold, CancellationToken ct = default);
        Task<bool> CheckInventoryAvailabilityAsync(long skuNo, long locationId, int requiredQuantity, CancellationToken ct = default);
        
        // ==================== Product Recommendations ====================
        Task<List<ProductSuggestionResponse>> GetRelatedProductSuggestionsAsync(long soldProductId, int limit = 5, CancellationToken ct = default);
        Task<List<ProductSuggestionResponse>> GetBundleProductSuggestionsAsync(long productId, int limit = 3, CancellationToken ct = default);
        
        // ==================== Profit Analysis ====================
        Task<ProfitAnalysisResponse> CalculateProfitAsync(long orderId, CancellationToken ct = default);
        Task<List<ProfitTrendResponse>> GetProfitTrendsAsync(long shopId, int monthsBack = 6, CancellationToken ct = default);
    }

    public class SoldProductService : ISoldProductService
    {
        private readonly IOrderRepository _orderRepository;
        private readonly ISdProductRepository _productRepository;
        private readonly ISkuInventoryRepository _skuInventoryRepository;
        private readonly ISkuRepository _skuRepository;
        private readonly ICacheService _cacheService;
        private const string CachePrefix = "sold_product_";

        public SoldProductService(
            IOrderRepository orderRepository,
            ISdProductRepository productRepository,
            ISkuInventoryRepository skuInventoryRepository,
            ISkuRepository skuRepository,
            ICacheService cacheService)
        {
            _orderRepository = orderRepository;
            _productRepository = productRepository;
            _skuInventoryRepository = skuInventoryRepository;
            _skuRepository = skuRepository;
            _cacheService = cacheService;
        }

        // ==================== Statistics ====================

        /// <summary>
        /// Lấy thống kê sản phẩm đã bán
        /// </summary>
        public async Task<SoldProductStatisticsResponse> GetSoldProductStatisticsAsync(
            long shopId,
            DateTime? startDate = null,
            DateTime? endDate = null,
            CancellationToken ct = default)
        {
            try
            {
                var cacheKey = $"{CachePrefix}statistics_{shopId}_{startDate:yyyyMMdd}_{endDate:yyyyMMdd}";
                
                // ✅ Try cache first
                var cached = await _cacheService.GetAsync<SoldProductStatisticsResponse>(cacheKey);
                if (cached != null)
                {
                    Log.Information("✅ Sold product statistics from cache");
                    return cached;
                }

                startDate ??= DateTime.UtcNow.AddMonths(-1);
                endDate ??= DateTime.UtcNow;

                // ✅ Get orders for shop
                var orders = await _orderRepository.GetOrdersByShopIdAndDateRangeAsync(
                    shopId, startDate.Value, endDate.Value, ct);

                if (!orders.Any())
                {
                    return new SoldProductStatisticsResponse { TotalItemsSold = 0 };
                }

                // ✅ Calculate statistics
                var stats = new SoldProductStatisticsResponse
                {
                    TotalItemsSold = orders.SelectMany(o => o.Items).Sum(i => i.Quantity),
                    TotalRevenue = orders.Sum(o => o.TotalAmount),
                    TotalOrders = orders.Count,
                    AverageOrderValue = orders.Count > 0 ? orders.Sum(o => o.TotalAmount) / orders.Count : 0,
                    UniqueProductsSold = orders.SelectMany(o => o.Items).Select(i => i.ProductId).Distinct().Count(),
                    DateRange = new { StartDate = startDate, EndDate = endDate }
                };

                // ✅ Cache result for 1 hour
                await _cacheService.SetAsync(cacheKey, stats, TimeSpan.FromHours(1));

                return stats;
            }
            catch (Exception ex)
            {
                Log.Error(ex, "❌ Error getting sold product statistics");
                throw;
            }
        }

        /// <summary>
        /// Lấy top sản phẩm bán chạy
        /// </summary>
        public async Task<List<TopSellingProductResponse>> GetTopSellingProductsAsync(
            long shopId,
            int limit = 10,
            CancellationToken ct = default)
        {
            try
            {
                var cacheKey = $"{CachePrefix}top_selling_{shopId}_{limit}";
                
                var cached = await _cacheService.GetAsync<List<TopSellingProductResponse>>(cacheKey);
                if (cached != null)
                {
                    return cached;
                }

                var orders = await _orderRepository.GetOrdersByShopIdAsync(shopId, ct);

                // ✅ Group by product and calculate
                var topProducts = orders
                    .SelectMany(o => o.Items)
                    .GroupBy(i => i.ProductId)
                    .Select(g => new TopSellingProductResponse
                    {
                        ProductId = g.Key,
                        TotalQuantitySold = g.Sum(i => i.Quantity),
                        TotalRevenue = g.Sum(i => i.UnitPrice * i.Quantity),
                        AverageUnitPrice = g.Average(i => i.UnitPrice),
                        OrderCount = g.Count()
                    })
                    .OrderByDescending(p => p.TotalQuantitySold)
                    .Take(limit)
                    .ToList();

                // ✅ Cache for 4 hours
                await _cacheService.SetAsync(cacheKey, topProducts, TimeSpan.FromHours(4));

                return topProducts;
            }
            catch (Exception ex)
            {
                Log.Error(ex, "❌ Error getting top selling products");
                throw;
            }
        }

        /// <summary>
        /// Phân tích doanh số bán hàng theo thời gian
        /// </summary>
        public async Task<SalesAnalysisResponse> GetSalesAnalysisAsync(
            long shopId,
            int monthsBack = 12,
            CancellationToken ct = default)
        {
            try
            {
                var startDate = DateTime.UtcNow.AddMonths(-monthsBack);
                var endDate = DateTime.UtcNow;

                var orders = await _orderRepository.GetOrdersByShopIdAndDateRangeAsync(
                    shopId, startDate, endDate, ct);

                // ✅ Group by month
                var monthlySales = orders
                    .GroupBy(o => new { o.PlacedAt.Year, o.PlacedAt.Month })
                    .Select(g => new MonthlySalesData
                    {
                        Year = g.Key.Year,
                        Month = g.Key.Month,
                        TotalRevenue = g.Sum(o => o.TotalAmount),
                        TotalOrders = g.Count(),
                        TotalItemsSold = g.SelectMany(o => o.Items).Sum(i => i.Quantity)
                    })
                    .OrderBy(m => m.Year)
                    .ThenBy(m => m.Month)
                    .ToList();

                var analysis = new SalesAnalysisResponse
                {
                    MonthlySalesData = monthlySales,
                    TrendDirection = CalculateTrendDirection(monthlySales),
                    GrowthRate = CalculateGrowthRate(monthlySales)
                };

                return analysis;
            }
            catch (Exception ex)
            {
                Log.Error(ex, "❌ Error getting sales analysis");
                throw;
            }
        }

        // ==================== Inventory Management ====================

        /// <summary>
        /// Kiểm tra mức tồn kho
        /// </summary>
        public async Task<ProductInventoryLevelResponse> CheckInventoryLevelAsync(
            long productId,
            CancellationToken ct = default)
        {
            try
            {
                // ✅ Get all SKUs for product
                var product = await _productRepository.GetProductByIdAsync(productId, ct);
                if (product == null)
                {
                    throw new AppValidationException("Product not found", AppErrorCode.NOT_FOUND, 404);
                }

                var skus = product.ProductSkus;
                var inventoryLevels = new List<SkuInventoryLevel>();

                foreach (var productSku in skus)
                {
                    var totalStock = await _skuInventoryRepository.GetTotalStockBySkuNoAsync(
                        productSku.Sku.SkuNo, ct);

                    inventoryLevels.Add(new SkuInventoryLevel
                    {
                        SkuNo = productSku.Sku.SkuNo,
                        SkuName = productSku.Sku.SkuName,
                        TotalStock = totalStock,
                        Status = GetInventoryStatus(totalStock)
                    });
                }

                return new ProductInventoryLevelResponse
                {
                    ProductId = productId,
                    ProductName = product.ProductName,
                    TotalInventory = inventoryLevels.Sum(i => i.TotalStock),
                    SkuInventories = inventoryLevels
                };
            }
            catch (Exception ex)
            {
                Log.Error(ex, "❌ Error checking inventory level");
                throw;
            }
        }

        /// <summary>
        /// Cập nhật tồn kho sau khi bán hàng
        /// </summary>
        public async Task<bool> UpdateInventoryAfterSaleAsync(
            long skuId,
            long locationId,
            int quantitySold,
            CancellationToken ct = default)
        {
            try
            {
                var lockKey = $"inventory_lock_{skuId}_{locationId}";
                var lockValue = Guid.NewGuid().ToString();

                // ✅ Use distributed lock to prevent race condition
                var (success, _) = await _cacheService.ExecuteWithLockAsync(
                    lockKey,
                    async (cancellationToken) =>
                    {
                        // Verify sufficient stock exists
                        var sku = await _skuRepository.GetByIdAsync(skuId, cancellationToken);
                        if (sku == null)
                        {
                            throw new AppValidationException("SKU not found", AppErrorCode.NOT_FOUND, 404);
                        }

                        // Update inventory (decrease stock)
                        var updateResult = await _skuInventoryRepository.UpdateStockAsync(
                            sku.SkuNo, locationId, -quantitySold, cancellationToken);

                        if (!updateResult)
                        {
                            throw new AppValidationException(
                                "Insufficient inventory", AppErrorCode.INVENTORY_INSUFFICIENT, 400);
                        }

                        Log.Information(
                            "✅ Inventory updated - SKU: {SkuNo}, Location: {LocationId}, Quantity: -{Quantity}",
                            sku.SkuNo, locationId, quantitySold);

                        return updateResult;
                    },
                    lockDuration: TimeSpan.FromSeconds(30),
                    maxRetries: 3,
                    retryDelayMs: 100,
                    cancellationToken: ct);

                return success;
            }
            catch (Exception ex)
            {
                Log.Error(ex, "❌ Error updating inventory after sale");
                throw;
            }
        }

        /// <summary>
        /// Kiểm tra hàng có sẵn không trước khi tạo đơn hàng
        /// </summary>
        public async Task<bool> CheckInventoryAvailabilityAsync(
            long skuNo,
            long locationId,
            int requiredQuantity,
            CancellationToken ct = default)
        {
            try
            {
                var inventory = await _skuInventoryRepository.GetInventoryBySkuNoAndLocationAsync(
                    skuNo.ToString(), locationId, ct);

                if (inventory == null)
                {
                    Log.Warning(
                        "⚠️ Inventory not found - SKU: {SkuNo}, Location: {LocationId}",
                        skuNo, locationId);
                    return false;
                }

                var isAvailable = inventory.Stock >= requiredQuantity;

                Log.Information(
                    "{Status} Inventory check - SKU: {SkuNo}, Required: {Required}, Available: {Available}",
                    isAvailable ? "✅" : "❌", skuNo, requiredQuantity, inventory.Stock);

                return isAvailable;
            }
            catch (Exception ex)
            {
                Log.Error(ex, "❌ Error checking inventory availability");
                return false;
            }
        }

        // ==================== Product Recommendations ====================

        /// <summary>
        /// Đề xuất sản phẩm liên quan dựa trên sản phẩm vừa mua
        /// </summary>
        public async Task<List<ProductSuggestionResponse>> GetRelatedProductSuggestionsAsync(
            long soldProductId,
            int limit = 5,
            CancellationToken ct = default)
        {
            try
            {
                var soldProduct = await _productRepository.GetProductByIdAsync(soldProductId, ct);
                if (soldProduct == null)
                {
                    return new List<ProductSuggestionResponse>();
                }

                // ✅ Get categories of sold product
                var categories = soldProduct.ProductCategories.Select(pc => pc.CategoryId).ToList();

                // ✅ Get other products in same categories
                var relatedProducts = await _productRepository.GetProductsByCategoryAsync(
                    categories, ct);

                var suggestions = relatedProducts
                    .Where(p => p.Id != soldProductId && !p.IsDeleted)
                    .Select(p => new ProductSuggestionResponse
                    {
                        ProductId = p.Id,
                        ProductName = p.ProductName,
                        RelevanceScore = 0.85 // Can be improved with ML
                    })
                    .Take(limit)
                    .ToList();

                return suggestions;
            }
            catch (Exception ex)
            {
                Log.Error(ex, "❌ Error getting related product suggestions");
                return new List<ProductSuggestionResponse>();
            }
        }

        /// <summary>
        /// Đề xuất combo sản phẩm thường bán cùng nhau
        /// </summary>
        public async Task<List<ProductSuggestionResponse>> GetBundleProductSuggestionsAsync(
            long productId,
            int limit = 3,
            CancellationToken ct = default)
        {
            try
            {
                var orders = await _orderRepository.GetOrdersByProductAsync(productId, ct);

                // ✅ Find frequently co-purchased products
                var coProducts = orders
                    .SelectMany(o => o.Items)
                    .Where(i => i.ProductId != productId)
                    .GroupBy(i => i.ProductId)
                    .Select(g => new { ProductId = g.Key, Count = g.Count() })
                    .OrderByDescending(x => x.Count)
                    .Take(limit)
                    .ToList();

                var suggestions = new List<ProductSuggestionResponse>();
                foreach (var coProduct in coProducts)
                {
                    var product = await _productRepository.GetProductByIdAsync(coProduct.ProductId, ct);
                    if (product != null)
                    {
                        suggestions.Add(new ProductSuggestionResponse
                        {
                            ProductId = product.Id,
                            ProductName = product.ProductName,
                            RelevanceScore = 0.90 // High relevance for bundle
                        });
                    }
                }

                return suggestions;
            }
            catch (Exception ex)
            {
                Log.Error(ex, "❌ Error getting bundle product suggestions");
                return new List<ProductSuggestionResponse>();
            }
        }

        // ==================== Profit Analysis ====================

        /// <summary>
        /// Tính toán lợi nhuận từ đơn hàng
        /// </summary>
        public async Task<ProfitAnalysisResponse> CalculateProfitAsync(
            long orderId,
            CancellationToken ct = default)
        {
            try
            {
                var order = await _orderRepository.GetByIdAsync(orderId, ct);
                if (order == null)
                {
                    throw new AppValidationException("Order not found", AppErrorCode.NOT_FOUND, 404);
                }

                decimal totalCost = 0;
                foreach (var item in order.Items)
                {
                    var sku = await _skuRepository.GetByIdAsync(item.SkuId, ct);
                    // Assuming SkuCost property exists
                    totalCost += (sku?.SkuPrice ?? 0) * item.Quantity;
                }

                var profit = order.TotalAmount - totalCost;
                var profitMargin = order.TotalAmount > 0 ? (profit / order.TotalAmount) * 100 : 0;

                return new ProfitAnalysisResponse
                {
                    OrderId = orderId,
                    Revenue = order.TotalAmount,
                    TotalCost = totalCost,
                    Profit = profit,
                    ProfitMarginPercentage = profitMargin
                };
            }
            catch (Exception ex)
            {
                Log.Error(ex, "❌ Error calculating profit");
                throw;
            }
        }

        /// <summary>
        /// Lấy xu hướng lợi nhuận theo thời gian
        /// </summary>
        public async Task<List<ProfitTrendResponse>> GetProfitTrendsAsync(
            long shopId,
            int monthsBack = 6,
            CancellationToken ct = default)
        {
            try
            {
                var startDate = DateTime.UtcNow.AddMonths(-monthsBack);
                var orders = await _orderRepository.GetOrdersByShopIdAndDateRangeAsync(
                    shopId, startDate, DateTime.UtcNow, ct);

                var profitTrends = orders
                    .GroupBy(o => new { o.PlacedAt.Year, o.PlacedAt.Month })
                    .Select(g => new ProfitTrendResponse
                    {
                        Year = g.Key.Year,
                        Month = g.Key.Month,
                        TotalRevenue = g.Sum(o => o.TotalAmount),
                        EstimatedProfit = g.Sum(o => o.TotalAmount) * 0.3m // Assumed 30% margin
                    })
                    .OrderBy(p => p.Year)
                    .ThenBy(p => p.Month)
                    .ToList();

                return profitTrends;
            }
            catch (Exception ex)
            {
                Log.Error(ex, "❌ Error getting profit trends");
                throw;
            }
        }

        // ==================== Helper Methods ====================

        private string GetInventoryStatus(int stock)
        {
            return stock switch
            {
                < 10 => "Critical",
                < 50 => "Low",
                < 200 => "Medium",
                _ => "Healthy"
            };
        }

        private string CalculateTrendDirection(List<MonthlySalesData> data)
        {
            if (data.Count < 2) return "Stable";

            var lastMonth = data[^1].TotalRevenue;
            var previousMonth = data[^2].TotalRevenue;

            return lastMonth > previousMonth ? "Upward" : lastMonth < previousMonth ? "Downward" : "Stable";
        }

        private decimal CalculateGrowthRate(List<MonthlySalesData> data)
        {
            if (data.Count < 2) return 0;

            var lastMonth = data[^1].TotalRevenue;
            var previousMonth = data[^2].TotalRevenue;

            return previousMonth > 0 ? ((lastMonth - previousMonth) / previousMonth) * 100 : 0;
        }
    }
}

// ==================== Response Models ====================
namespace ShopDev.Application.Models
{
    public class SoldProductStatisticsResponse
    {
        public int TotalItemsSold { get; set; }
        public decimal TotalRevenue { get; set; }
        public int TotalOrders { get; set; }
        public decimal AverageOrderValue { get; set; }
        public int UniqueProductsSold { get; set; }
        public dynamic? DateRange { get; set; }
    }

    public class TopSellingProductResponse
    {
        public long ProductId { get; set; }
        public int TotalQuantitySold { get; set; }
        public decimal TotalRevenue { get; set; }
        public decimal AverageUnitPrice { get; set; }
        public int OrderCount { get; set; }
    }

    public class SalesAnalysisResponse
    {
        public List<MonthlySalesData> MonthlySalesData { get; set; } = new();
        public string TrendDirection { get; set; } = string.Empty;
        public decimal GrowthRate { get; set; }
    }

    public class MonthlySalesData
    {
        public int Year { get; set; }
        public int Month { get; set; }
        public decimal TotalRevenue { get; set; }
        public int TotalOrders { get; set; }
        public int TotalItemsSold { get; set; }
    }

    public class ProductInventoryLevelResponse
    {
        public long ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public int TotalInventory { get; set; }
        public List<SkuInventoryLevel> SkuInventories { get; set; } = new();
    }

    public class SkuInventoryLevel
    {
        public long SkuNo { get; set; }
        public string SkuName { get; set; } = string.Empty;
        public int TotalStock { get; set; }
        public string Status { get; set; } = string.Empty; // Critical, Low, Medium, Healthy
    }

    public class ProductSuggestionResponse
    {
        public long ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public decimal RelevanceScore { get; set; } // 0-1
    }

    public class ProfitAnalysisResponse
    {
        public long OrderId { get; set; }
        public decimal Revenue { get; set; }
        public decimal TotalCost { get; set; }
        public decimal Profit { get; set; }
        public decimal ProfitMarginPercentage { get; set; }
    }

    public class ProfitTrendResponse
    {
        public int Year { get; set; }
        public int Month { get; set; }
        public decimal TotalRevenue { get; set; }
        public decimal EstimatedProfit { get; set; }
    }
}

graph TD
    A["Sản phẩm Đã Bán"] --> B["1. Thống Kê & Phân Tích"]
    A --> C["2. Quản Lý Tồn Kho"]
    A --> D["3. Đề Xuất Sản Phẩm"]
    A --> E["4. Phân Tích Lợi Nhuận"]
    
    B --> B1["Tổng doanh số"]
    B --> B2["Sản phẩm hot"]
    B --> B3["Xu hướng bán hàng"]
    
    C --> C1["Kiểm tra tồn kho"]
    C --> C2["Cập nhật sau bán"]
    C --> C3["Cảnh báo hàng tồn"]
    
    D --> D1["Sản phẩm liên quan"]
    D --> D2["Combo bán cùng"]
    
    E --> E1["Tính lợi nhuận"]
    E --> E2["Xu hướng lợi nhuận"]
    
    style A fill:#4CAF50
    style B fill:#2196F3
    style C fill:#FF9800
    style D fill:#9C27B0
    style E fill:#F44336
