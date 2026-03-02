namespace ShopDev.Application.Mapper
    {
    using ShopDev.Application.Models;
    using ShopDev.Domain.Entities;
    public static class ToDiscountResponseMapper
    {
        public static DiscountResponse ToDiscountResponse(Discount discount)
        {
            return new DiscountResponse
            {
                Id = discount.Id,
                Code = discount.Code,
                Description = discount.Description,
                Percentage = discount.Percentage,
                Amount = discount.Amount,
                IsActive = discount.IsActive,
                StartsAt = discount.StartsAt,
                EndsAt = discount.EndsAt,
                UsageLimit = discount.UsageLimit,
                UsedCount = discount.UsedCount,
                IsStackable = discount.IsStackable
            };
        }
        public static List<DiscountResponse> ToAdminDiscountResponseList(List<Discount> discounts)
        {
            return discounts.Select(ToAdminDiscountResponse).ToList();
        }
        public static DiscountResponse ToAdminDiscountResponse(Discount discount)
        {
            return new DiscountResponse
            {
                Id = discount.Id,
                Code = discount.Code,
                Description = discount.Description,
                Percentage = discount.Percentage,
                Amount = discount.Amount,
                IsActive = discount.IsActive,
                StartsAt = discount.StartsAt,
                EndsAt = discount.EndsAt,
                UsageLimit = discount.UsageLimit,
                UsedCount = discount.UsedCount,
                IsStackable = discount.IsStackable,
                CreatedAt = discount.CreatedAt != default ? discount.CreatedAt : null,
                UpdatedAt = discount.UpdatedAt != default ? discount.UpdatedAt : null
            };
        }
        public static List<DiscountResponse> ToDiscountResponseList(List<Discount> discounts)
        {
            return discounts.Select(ToDiscountResponse).ToList();
        }
    }
}
