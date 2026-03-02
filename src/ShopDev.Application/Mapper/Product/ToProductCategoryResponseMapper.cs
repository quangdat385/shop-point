namespace ShopDev.Application.Mapper;

using ShopDev.Application.Models;
using ShopDev.Domain.Entities;

public static class ToProductCategoryResponseMapper
{
    /// <summary>
    /// Maps ProductCategory to ProductCategoryResponse
    /// Note: Category is mapped without ProductCategories to avoid circular references
    /// </summary>
    public static ProductCategoryResponse ToProductCategoryResponse(ProductCategory pc)
    {
        return new ProductCategoryResponse
        {
            ProductId = pc.ProductId,
            CategoryId = pc.CategoryId,
            Category = pc.Category != null ?
                ToCategoryResponseMapper.ToCategoryResponse(pc.Category)
                : null,
            SdProduct = pc.SdProduct != null ?
                ToSdProductResponseMapper.ToSdProductResponse(pc.SdProduct) : null
        };
    }

    public static List<ProductCategoryResponse> ToProductCategoryResponseList(List<ProductCategory> productCategories)
    {
        var responses = new List<ProductCategoryResponse>();
        foreach (var pc in productCategories)
        {
            responses.Add(ToProductCategoryResponse(pc));
        }
        return responses;
    }
    public static ProductCategoryResponse ToAdminProductCategoryResponse(ProductCategory pc)
    {
        return new ProductCategoryResponse
        {
            ProductId = pc.ProductId,
            CategoryId = pc.CategoryId,
            Category = pc.Category != null ?
                ToCategoryResponseMapper.ToCategoryResponse(pc.Category)
                : null,
            SdProduct = pc.SdProduct != null ?
                ToSdProductResponseMapper.ToAdminSdProductResponse(pc.SdProduct) : null,
            CreatedAt = pc.CreatedAt != default ? pc.CreatedAt : null,
            UpdatedAt = pc.UpdatedAt != default ? pc.UpdatedAt : null
        };
    }

    public static List<ProductCategoryResponse> ToAdminProductCategoryResponseList(List<ProductCategory> productCategories)
    {
        var responses = new List<ProductCategoryResponse>();
        foreach (var pc in productCategories)
        {
            responses.Add(ToAdminProductCategoryResponse(pc));
        }
        return responses;
    }
}
