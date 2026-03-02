namespace ShopDev.Application.Mapper
{
    using ShopDev.Application.Utils;
    using ShopDev.Application.Models;
    using ShopDev.Domain.Entities;

    public static class ToSdProductResponseMapper
    {
        public static SdProductResponse ToSdProductResponse(SdProduct product)
        {
            var categories = new List<ProductCategory>();
            if (product.ProductCategories != null && product.ProductCategories.Count > 0)
            {
                foreach (var pc in product.ProductCategories)
                {
                    pc.SdProduct = null; // Avoid circular reference
                    categories.Add(pc);
                }
            }
            var prodAttrObj = JsonSerializerHelper.FromJson<object>(product.ProductAttrs ?? "{}") ?? new
            {
            };
            return new SdProductResponse
            {
                Id = product.Id,
                SpuNo = product.SpuNo,
                ProductName = product.ProductName,
                ProductDesc = product.ProductDesc,
                ProductType = product.ProductType,
                ProductAttrs = prodAttrObj,
                Uom = product.Uom,
                Sort = product.Sort,
                ShopId = product.ShopId,
                ProductMedias = ToProductMediaResponseMapper.ToProductMediaResponseList(product.ProductMedias),
                ProductCategories = product.ProductCategories != null && product.ProductCategories.Count > 0 ?
                   ToProductCategoryResponseMapper.ToProductCategoryResponseList(categories) :
                    new List<ProductCategoryResponse>(),
                ProductLocations = product.ProductLocations != null && product.ProductLocations.Count > 0 ?
                    ToProductLocationResponseMapper.ToProductLocationResponseList(product.ProductLocations) :
                    new List<ProductLocationResponse>(),
                ProductDiscounts = ToProductDiscountResponseMapper.ToProductDiscountResponseList(product.ProductDiscounts),
                ProductSkus = product.ProductSkus != null && product.ProductSkus.Count > 0 ?
                    ToProductSkuResponseMapper.ToProductSkuResponseList(product.ProductSkus) :
                    new List<ProductSkuResponse>(),
                Brand = product.Brand != null ?
                    ToBrandResponseMapper.ToBrandResponse(product.Brand) :
                    null,
                ProductSold = product.ProductSold != null ?
                    ToProductSoldResponseMapper.ToProductSoldResponse(product.ProductSold) :
                    null,
                LikesCount = product.ProductLikes != null ? product.ProductLikes.Count : 0,
                ProductComments = product.ProductComments != null ?
                    ToProductCommentResponseMapper.ToProductCommentResponseList(product.ProductComments) :
                    new List<ProductCommentResponse>(),
                ProductRates = product.ProductRates != null ?
                    ToProductRateResponseMapper.ToProductRateResponseList(product.ProductRates) :
                    new List<ProductRateResponse>(),
                Inventories = product.Inventories != null ?
                    ToInventoryResponseMapper.ToInventoryResponseList(product.Inventories) :
                    new List<InventoryResponse>()
            };
        }
        public static SdProductResponse ToAdminSdProductResponse(SdProduct product)
        {
            var categories = new List<ProductCategory>();
            if (product.ProductCategories != null && product.ProductCategories.Count > 0)
            {
                foreach (var pc in product.ProductCategories)
                {
                    pc.SdProduct = null; // Avoid circular reference
                    categories.Add(pc);
                }
            }
            var prodAttrObj = JsonSerializerHelper.FromJson<object>(product.ProductAttrs ?? "{}") ?? new
            {
            };
            return new SdProductResponse
            {
                Id = product.Id,
                SpuNo = product.SpuNo,
                ProductName = product.ProductName,
                ProductDesc = product.ProductDesc,
                ProductStatus = product.ProductStatus,
                ProductType = product.ProductType,
                ProductAttrs = prodAttrObj,
                Uom = product.Uom,
                IsDeleted = product.IsDeleted,
                Sort = product.Sort,
                ShopId = product.ShopId,
                CreatedAt = product.CreatedAt != default ? product.CreatedAt : null,
                UpdatedAt = product.UpdatedAt != default ? product.UpdatedAt : null,
                ProductMedias = ToProductMediaResponseMapper.ToAdminProductMediaResponseList(product.ProductMedias),
                ProductCategories = product.ProductCategories != null && product.ProductCategories.Count > 0 ?
                   ToProductCategoryResponseMapper.ToAdminProductCategoryResponseList(categories) :
                    new List<ProductCategoryResponse>(),
                ProductLocations = ToProductLocationResponseMapper.ToAdminProductLocationResponseList(product.ProductLocations),
                ProductDiscounts = ToProductDiscountResponseMapper.ToAdminProductDiscountResponseList(product.ProductDiscounts),
                ProductSkus = ToProductSkuResponseMapper.ToAdminProductSkuResponseList(product.ProductSkus),
                Brand = product.Brand != null ? ToBrandResponseMapper.ToBrandResponse(product.Brand) : null,
                ProductSold = product.ProductSold != null ? ToProductSoldResponseMapper.ToProductSoldResponse(product.ProductSold) : null,
                LikesCount = product.ProductLikes != null ? product.ProductLikes.Count : 0,
                ProductComments = product.ProductComments != null ?
                    ToProductCommentResponseMapper.ToAdminProductCommentResponseList(product.ProductComments) :
                    new List<ProductCommentResponse>(),
                ProductRates = product.ProductRates != null ?
                    ToProductRateResponseMapper.ToAdminProductRateResponseList(product.ProductRates) :
                    new List<ProductRateResponse>(),
                Inventories = product.Inventories != null ?
                    ToInventoryResponseMapper.ToAdminInventoryResponseList(product.Inventories) :
                    new List<InventoryResponse>()
            };
        }
        public static List<SdProductResponse> ToSdProductResponseList(List<SdProduct> products)
        {
            var responses = new List<SdProductResponse>();
            foreach (var product in products)
            {
                responses.Add(ToSdProductResponse(product));
            }
            return responses;
        }
        public static List<SdProductResponse> ToAdminSdProductResponseList(List<SdProduct> products)
        {
            var responses = new List<SdProductResponse>();
            foreach (var product in products)
            {
                responses.Add(ToAdminSdProductResponse(product));
            }
            return responses;
        }
    }
}
