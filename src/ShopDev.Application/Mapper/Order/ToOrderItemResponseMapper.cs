namespace ShopDev.Application.Mapper
{
    using ShopDev.Application.Models;
    using ShopDev.Domain.Entities;
    using System.Collections.Generic;

    public class ToOrderItemResponseMapper
    {
        public static OrderItemResponse ToOrderItemResponse(OrderItem orderItem)
        {
            return new OrderItemResponse
            {
                Id = orderItem.Id,
                OrderId = orderItem.OrderId,
                ProductId = orderItem.ProductId,
                ShopId = orderItem.ShopId,
                StoreId = orderItem.StoreId,
                ProductName = orderItem.ProductName,
                Quantity = orderItem.Quantity,
                UnitPrice = orderItem.UnitPrice,
                LineTotal = orderItem.LineTotal
            };
        }

        public static OrderItemResponse ToAdminOrderItemResponse(OrderItem orderItem)
        {
            return new OrderItemResponse
            {
                Id = orderItem.Id,
                OrderId = orderItem.OrderId,
                ProductId = orderItem.ProductId,
                ShopId = orderItem.ShopId,
                StoreId = orderItem.StoreId,
                ProductName = orderItem.ProductName,
                Quantity = orderItem.Quantity,
                UnitPrice = orderItem.UnitPrice,
                LineTotal = orderItem.LineTotal,
                CreatedAt = orderItem.CreatedAt != default ? orderItem.CreatedAt : null,
                UpdatedAt = orderItem.UpdatedAt != default ? orderItem.UpdatedAt : null
            };
        }

        public static List<OrderItemResponse> ToOrderItemResponseList(List<OrderItem> orderItems)
        {
            List<OrderItemResponse> orderItemResponses = new List<OrderItemResponse>();
            foreach (var orderItem in orderItems)
            {
                orderItemResponses.Add(ToOrderItemResponse(orderItem));
            }
            return orderItemResponses;
        }

        public static List<OrderItemResponse> ToAdminOrderItemResponseList(List<OrderItem> orderItems)
        {
            List<OrderItemResponse> orderItemResponses = new List<OrderItemResponse>();
            foreach (var orderItem in orderItems)
            {
                orderItemResponses.Add(ToAdminOrderItemResponse(orderItem));
            }
            return orderItemResponses;
        }
    }
}
