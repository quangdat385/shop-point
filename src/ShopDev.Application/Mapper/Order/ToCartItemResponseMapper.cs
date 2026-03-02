namespace ShopDev.Application.Mapper
{
    using ShopDev.Application.Models;
    using ShopDev.Domain.Entities;
    using System.Collections.Generic;

    public class ToCartItemResponseMapper
    {
        public static CartItemResponse ToCartItemResponse(CartItem cartItem)
        {
            return new CartItemResponse
            {
                Id = cartItem.Id,
                CartId = cartItem.CartId,
                ProductId = cartItem.ProductId,
                ShopId = cartItem.ShopId,
                StoreId = cartItem.StoreId,
                SkuId = cartItem.SkuId,
                ProductName = cartItem.ProductName,
                Quantity = cartItem.Quantity,
                UnitPrice = cartItem.UnitPrice,
                Sku = cartItem.Sku != null ? ToSkuResponseMapper.ToSkuResponse(cartItem.Sku) : new SkuResponse(),
            };
        }

        public static CartItemResponse ToAdminCartItemResponse(CartItem cartItem)
        {
            return new CartItemResponse
            {
                Id = cartItem.Id,
                CartId = cartItem.CartId,
                ProductId = cartItem.ProductId,
                ShopId = cartItem.ShopId,
                StoreId = cartItem.StoreId,
                SkuId = cartItem.SkuId,
                ProductName = cartItem.ProductName,
                Quantity = cartItem.Quantity,
                UnitPrice = cartItem.UnitPrice,
                CreatedAt = cartItem.CreatedAt != default ? cartItem.CreatedAt : null,
                UpdatedAt = cartItem.UpdatedAt != default ? cartItem.UpdatedAt : null,
                Sku = cartItem.Sku != null ? ToSkuResponseMapper.ToSkuResponse(cartItem.Sku) : new SkuResponse(),
            };
        }

        public static List<CartItemResponse> ToCartItemResponseList(List<CartItem> cartItems)
        {
            List<CartItemResponse> cartItemResponses = new List<CartItemResponse>();
            foreach (var cartItem in cartItems)
            {
                cartItemResponses.Add(ToCartItemResponse(cartItem));
            }
            return cartItemResponses;
        }

        public static List<CartItemResponse> ToAdminCartItemResponseList(List<CartItem> cartItems)
        {
            List<CartItemResponse> cartItemResponses = new List<CartItemResponse>();
            foreach (var cartItem in cartItems)
            {
                cartItemResponses.Add(ToAdminCartItemResponse(cartItem));
            }
            return cartItemResponses;
        }
    }
}
