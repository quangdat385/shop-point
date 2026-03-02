namespace ShopDev.Application.Mapper
{
    using ShopDev.Application.Models;
    using ShopDev.Domain.Entities;
    using System.Collections.Generic;

    public static class ToInvenReservationResponseMapper
    {
        public static InvenReservationResponse ToInvenReservationResponse(InvenReservation invenReservation)
        {
            return new InvenReservationResponse
            {
                Id = invenReservation.Id,
                InventoryId = invenReservation.InventoryId,
                Quantity = invenReservation.Quantity,
                CartId = invenReservation.CartId,
                CartItemId = invenReservation.CartItemId,
                ExpiredAt = invenReservation.ExpiredAt,
                IsActive = invenReservation.IsActive,
                CartItem = invenReservation.CartItem != null ? ToCartItemResponseMapper.ToCartItemResponse(invenReservation.CartItem) : null,
                Cart = invenReservation.Cart != null ? ToCartResponseMapper.ToCartResponse(invenReservation.Cart) : null,
                Inventory = invenReservation.Inventory != null ? ToInventoryResponseMapper.ToInventoryResponse(invenReservation.Inventory) : null,
            };
        }

        public static InvenReservationResponse ToAdminInvenReservationResponse(InvenReservation invenReservation)
        {
            return new InvenReservationResponse
            {
                Id = invenReservation.Id,
                InventoryId = invenReservation.InventoryId,
                Quantity = invenReservation.Quantity,
                CartId = invenReservation.CartId,
                CartItemId = invenReservation.CartItemId,
                CreateAt = invenReservation.CreateAt,
                UpdatedAt = invenReservation.UpdatedAt,
                ExpiredAt = invenReservation.ExpiredAt,
                IsActive = invenReservation.IsActive,
                CartItem = invenReservation.CartItem != null ? ToCartItemResponseMapper.ToAdminCartItemResponse(invenReservation.CartItem) : null,
                Cart = invenReservation.Cart != null ? ToCartResponseMapper.ToAdminCartResponse(invenReservation.Cart) : null,
                Inventory = invenReservation.Inventory != null ? ToInventoryResponseMapper.ToAdminInventoryResponse(invenReservation.Inventory) : null,
            };
        }

        public static List<InvenReservationResponse> ToInvenReservationResponseList(List<InvenReservation> invenReservations)
        {
            List<InvenReservationResponse> responses = new List<InvenReservationResponse>();
            foreach (var invenReservation in invenReservations)
            {
                responses.Add(ToInvenReservationResponse(invenReservation));
            }
            return responses;
        }

        public static List<InvenReservationResponse> ToAdminInvenReservationResponseList(List<InvenReservation> invenReservations)
        {
            List<InvenReservationResponse> responses = new List<InvenReservationResponse>();
            foreach (var invenReservation in invenReservations)
            {
                responses.Add(ToAdminInvenReservationResponse(invenReservation));
            }
            return responses;
        }
    }
}
