namespace ShopDev.Application.Mapper
{
    using ShopDev.Application.Models;
    using ShopDev.Domain.Entities;
    public static class ToProductSoldResponseMapper
    {
        public static ProductSoldResponse ToProductSoldResponse(ProductSold productSold)
        {
            return new ProductSoldResponse
            {
                Id = productSold.Id,
                ProductId = productSold.ProductId,
                Sold = productSold.Sold,
                CreatedAt = null,
                UpdatedAt = null
            };
        }
        public static List<ProductSoldResponse> ToProductSoldResponseList(List<ProductSold> productSolds)
        {
            List<ProductSoldResponse> productSoldResponses = new List<ProductSoldResponse>();
            foreach (var productSold in productSolds)
            {
                productSoldResponses.Add(ToProductSoldResponse(productSold));
            }
            return productSoldResponses;
        }
        public static ProductSoldResponse ToAdminProductSoldResponse(ProductSold productSold)
        {
            return new ProductSoldResponse
            {
                Id = productSold.Id,
                ProductId = productSold.ProductId,
                Sold = productSold.Sold,
                CreatedAt = productSold.CreatedAt != default ? productSold.CreatedAt : null,
                UpdatedAt = productSold.UpdatedAt != default ? productSold.UpdatedAt : null
            };
        }
        public static List<ProductSoldResponse> ToAdminProductSoldResponseList(List<ProductSold> productSolds)
        {
            List<ProductSoldResponse> productSoldResponses = new List<ProductSoldResponse>();
            foreach (var productSold in productSolds)
            {
                productSoldResponses.Add(ToAdminProductSoldResponse(productSold));
            }
            return productSoldResponses;
        }
    }
}
