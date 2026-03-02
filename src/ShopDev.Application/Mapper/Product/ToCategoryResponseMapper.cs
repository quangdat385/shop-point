namespace ShopDev.Application.Mapper
{
    using ShopDev.Application.Models;
    using ShopDev.Domain.Entities;
    
    public static class ToCategoryResponseMapper
    {
        /// <summary>
        /// Maps Category to CategoryResponse without ProductCategories to avoid circular references
        /// </summary>
        public static CategoryResponse ToCategoryResponse(Category category)
        {
            return new CategoryResponse
            {
                Id = category.Id,
                Name = category.Name,
                Slug = category.Slug,
                Description = category.Description,
                ParentId = category.ParentId,
                IsActive = category.IsActive,
                ChildCategories = category.ChildCategories.Count > 0 ? 
                    ToCategoryResponseList(category.ChildCategories) : 
                    new List<CategoryResponse>(),
            };
        }

        public static CategoryResponse ToAdminCategoryResponse(Category category)
        {
            return new CategoryResponse
            {
                Id = category.Id,
                Name = category.Name,
                Slug = category.Slug,
                Description = category.Description,
                ParentId = category.ParentId,
                IsActive = category.IsActive,
                Sort = category.Sort,
                CreatedAt = category.CreatedAt != default ? category.CreatedAt : null,
                UpdatedAt = category.UpdatedAt != default ? category.UpdatedAt : null,
                ChildCategories = category.ChildCategories.Count > 0 ? 
                    ToAdminCategoryResponseList(category.ChildCategories) : 
                    new List<CategoryResponse>(),
            };
        }

        public static List<CategoryResponse> ToCategoryResponseList(List<Category> categories)
        {
            List<CategoryResponse> categoryResponses = new List<CategoryResponse>();
            foreach (var category in categories)
            {
                categoryResponses.Add(ToCategoryResponse(category));
            }
            return categoryResponses;
        }

        public static List<CategoryResponse> ToAdminCategoryResponseList(List<Category> categories)
        {
            List<CategoryResponse> categoryResponses = new List<CategoryResponse>();
            foreach (var category in categories)
            {
                categoryResponses.Add(ToAdminCategoryResponse(category));
            }
            return categoryResponses;
        }
    }
}
