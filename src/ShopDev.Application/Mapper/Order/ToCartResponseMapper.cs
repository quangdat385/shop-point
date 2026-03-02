namespace ShopDev.Application.Mapper
{
    using ShopDev.Application.Models;
    using ShopDev.Domain.Entities;
    using System.Collections.Generic;

    public class ToCartResponseMapper
    {
        public static CartResponse ToCartResponse(Cart cart)
        {
            return new CartResponse
            {
                Id = cart.Id,
                UserId = cart.UserId,
                Items = cart.Items != null ? ToCartItemResponseMapper.ToCartItemResponseList(cart.Items) : new List<CartItemResponse>(),
                TotalQuantity = cart.TotalQuantity,
                TotalAmount = cart.TotalAmount,
                IsCheckedOut = cart.IsCheckedOut,
                UserBase = cart.UserBase != null ? ToUserBaseResponseMapper.ToUserBaseResponse(cart.UserBase) : new UserBaseResponse()
            };
        }

        public static CartResponse ToAdminCartResponse(Cart cart)
        {
            return new CartResponse
            {
                Id = cart.Id,
                UserId = cart.UserId,
                Items = cart.Items != null ? ToCartItemResponseMapper.ToAdminCartItemResponseList(cart.Items) : new List<CartItemResponse>(),
                TotalQuantity = cart.TotalQuantity,
                TotalAmount = cart.TotalAmount,
                IsCheckedOut = cart.IsCheckedOut,
                CreatedAt = cart.CreatedAt != default ? cart.CreatedAt : null,
                UpdatedAt = cart.UpdatedAt != default ? cart.UpdatedAt : null,
                UserBase = cart.UserBase != null ? ToUserBaseResponseMapper.ToUserBaseResponse(cart.UserBase) : new UserBaseResponse()
            };
        }

        public static List<CartResponse> ToCartResponseList(List<Cart> carts)
        {
            List<CartResponse> cartResponses = new List<CartResponse>();
            foreach (var cart in carts)
            {
                cartResponses.Add(ToCartResponse(cart));
            }
            return cartResponses;
        }

        public static List<CartResponse> ToAdminCartResponseList(List<Cart> carts)
        {
            List<CartResponse> cartResponses = new List<CartResponse>();
            foreach (var cart in carts)
            {
                cartResponses.Add(ToAdminCartResponse(cart));
            }
            return cartResponses;
        }
    }
}
