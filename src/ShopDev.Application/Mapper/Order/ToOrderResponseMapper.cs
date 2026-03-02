namespace ShopDev.Application.Mapper
{
    using ShopDev.Application.Models;
    using ShopDev.Domain.Entities;
    using System.Collections.Generic;

    public class ToOrderResponseMapper
    {
        public static OrderResponse ToOrderResponse(Order order)
        {
            return new OrderResponse
            {
                Id = order.Id,
                OrderNumber = order.OrderNumber,
                UserId = order.UserId,
                CartId = order.CartId,
                SubTotal = order.SubTotal,
                TaxAmount = order.TaxAmount,
                DiscountAmount = order.DiscountAmount,
                TotalAmount = order.TotalAmount,
                Status = order.Status,
                Notes = order.Notes,
                PlacedAt = order.PlacedAt,
                UpdatedAt = order.UpdatedAt,
                Items = order.Items != null ? ToOrderItemResponseMapper.ToOrderItemResponseList(order.Items) : new List<OrderItemResponse>(),
                UserBase = order.UserBase != null ? ToUserBaseResponseMapper.ToUserBaseResponse(order.UserBase) : new UserBaseResponse(),
                Cart = order.Cart != null ? ToCartResponseMapper.ToCartResponse(order.Cart) : new CartResponse()
            };
        }

        public static OrderResponse ToAdminOrderResponse(Order order)
        {
            return new OrderResponse
            {
                Id = order.Id,
                OrderNumber = order.OrderNumber,
                UserId = order.UserId,
                CartId = order.CartId,
                SubTotal = order.SubTotal,
                TaxAmount = order.TaxAmount,
                DiscountAmount = order.DiscountAmount,
                TotalAmount = order.TotalAmount,
                Status = order.Status,
                Notes = order.Notes,
                PlacedAt = order.PlacedAt,
                UpdatedAt = order.UpdatedAt,
                Items = order.Items != null ? ToOrderItemResponseMapper.ToAdminOrderItemResponseList(order.Items) : new List<OrderItemResponse>(),
                UserBase = order.UserBase != null ? ToUserBaseResponseMapper.ToUserBaseResponse(order.UserBase) : new UserBaseResponse(),
                Cart = order.Cart != null ? ToCartResponseMapper.ToAdminCartResponse(order.Cart) : new CartResponse()
            };
        }

        public static List<OrderResponse> ToOrderResponseList(List<Order> orders)
        {
            List<OrderResponse> orderResponses = new List<OrderResponse>();
            foreach (var order in orders)
            {
                orderResponses.Add(ToOrderResponse(order));
            }
            return orderResponses;
        }

        public static List<OrderResponse> ToAdminOrderResponseList(List<Order> orders)
        {
            List<OrderResponse> orderResponses = new List<OrderResponse>();
            foreach (var order in orders)
            {
                orderResponses.Add(ToAdminOrderResponse(order));
            }
            return orderResponses;
        }
    }
}
