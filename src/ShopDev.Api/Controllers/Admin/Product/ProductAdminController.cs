namespace ShopDev.Api.Controllers
{
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.Authorization;
    using ShopDev.Application.Interfaces;
    using ShopDev.Application.Models;
    using ShopDev.Api.DTOs;
    using Microsoft.Extensions.Logging;
    using ShopDev.Application.Shared;
    using ShopDev.Domain.Entities;

    [ApiController]
    [Route("api/v1/admin/products")]
    [Authorize]
    public class ProductAdminController : BaseApiController
    {
        private readonly IProductService _productService;
        private readonly ILogger<ProductAdminController> _logger;
        public ProductAdminController(
            IProductService productService,
            ILogger<ProductAdminController> logger
        )
        {
            _productService = productService;
            _logger = logger;
        }
        // category endpoint
        [Authorize(Policy = "RequireShopStaff")]
        [ProducesResponseType(typeof(SuccessResponse<CategoryResponse, ProductAdminController>), 200)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 400)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 401)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 403)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 404)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 500)]
        [HttpGet("category/get-by-id/{id}")]
        public async Task<IActionResult> GetProductsByCategoryId(
            [FromRoute] int id,
            [FromQuery] bool isActive = true
            )
        {
            var category = await _productService.GetCategoryByIdAsync(id, true, isActive);
            var response = new SuccessResponse<CategoryResponse, ProductAdminController>(
                category,
                "Category retrieved successfully.",
                (int)AppSuccessCode.GET_RESOURCE_SUCCESSFULLY,
                _logger
            );
            return Ok(response);
        }
        [Authorize(Policy = "RequireShopStaff")]
        [ProducesResponseType(typeof(SuccessResponse<PaginationResponse<CategoryResponse>, ProductAdminController>), 200)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 400)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 401)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 403)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 404)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 500)]
        [HttpGet("category/get-all")]
        public async Task<IActionResult> GetAllCategories(
            [FromQuery] bool isActive,
            [FromQuery] int page = 1,
            [FromQuery] int limit = 50,
            [FromQuery] string Field = "CreatedAt",
            [FromQuery] string Order = "desc"
            )
        {
            SortByRequest sort = new SortByRequest
            {
                Field = Field,
                Order = Order
            };
            var categories = await _productService.GetAllCategoriesAsync(isActive, sort, page, limit);
            var response = new SuccessResponse<PaginationResponse<CategoryResponse>, ProductAdminController>(
                categories,
                "Categories retrieved successfully.",
                (int)AppSuccessCode.GET_RESOURCE_SUCCESSFULLY,
                _logger
            );
            return Ok(response);
        }
        [Authorize(Policy = "RequireAdmin")]
        [ProducesResponseType(typeof(SuccessResponse<CategoryResponse, ProductAdminController>), 200)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 400)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 401)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 403)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 404)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 500)]
        [HttpPost("category/create")]
        public async Task<IActionResult> CreateCategory(
            [FromBody] CategoryDto categoryDto
            )
        {
            var category = new Category
            {
                Name = categoryDto.Name,
                Slug = categoryDto.Slug,
                Description = categoryDto.Description,
                ParentId = categoryDto.ParentId,
                IsActive = categoryDto.IsActive,
                Sort = categoryDto.Sort
            };
            var createdCategory = await _productService.AddCategoryAsync(category);
            var response = new SuccessResponse<CategoryResponse, ProductAdminController>(
                createdCategory,
                "Category created successfully.",
                (int)AppSuccessCode.CREATE_RESOURCE_SUCCESSFULLY,
                _logger
            );
            return Ok(response);
        }
        [Authorize(Policy = "RequireAdmin")]
        [ProducesResponseType(typeof(SuccessResponse<CategoryResponse, ProductAdminController>), 200)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 400)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 401)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 403)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 404)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 500)]
        [HttpPut("category/update/{id}")]
        public async Task<IActionResult> UpdateCategory(
            [FromRoute] long id,
            [FromBody] UpdateCategoryDto categoryDto
            )
        {
            var category = new Category
            {
                Name = categoryDto.Name ?? " ",
                Slug = categoryDto.Slug ?? " ",
                Description = categoryDto.Description ?? " ",
                ParentId = categoryDto.ParentId ?? 0,
                Sort = categoryDto.Sort ?? -1
            };
            var updatedCategory = await _productService.UpdateCategoryAsync(category, id);
            var response = new SuccessResponse<CategoryResponse, ProductAdminController>(
                updatedCategory,
                "Category updated successfully.",
                (int)AppSuccessCode.UPDATE_RESOURCE_SUCCESSFULLY,
                _logger
            );
            return Ok(response);
        }
        [Authorize(Policy = "RequireAdmin")]
        [ProducesResponseType(typeof(SuccessResponse<CategoryResponse, ProductAdminController>), 200)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 400)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 401)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 403)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 404)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 500)]
        [HttpPut("category/update-is-active/{id}")]
        public async Task<IActionResult> UpdateIsActiveCategoryAsync(
            [FromRoute] long id,
            [FromQuery] bool isActive
            )
        {
            var category = new Category
            {
                IsActive = isActive
            };
            var updatedCategory = await _productService.UpdateIsActiveCategoryAsync(isActive, id);
            var response = new SuccessResponse<CategoryResponse, ProductAdminController>(
                updatedCategory,
                "Category updated successfully.",
                (int)AppSuccessCode.UPDATE_RESOURCE_SUCCESSFULLY,
                _logger
            );
            return Ok(response);
        }
        [Authorize(Policy = "RequireSystemAdmin")]
        [ProducesResponseType(typeof(SuccessResponse<string, ProductAdminController>), 200)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 400)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 401)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 403)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 404)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 500)]
        [HttpDelete("category/delete-by-id/{id}")]
        public async Task<IActionResult> DeleteCategoryAsync(
          [FromRoute] long id
          )
        {
            await _productService.DeleteCategoryAsync(id);
            var response = new SuccessResponse<string, ProductAdminController>(
                "Delete Successfully",
                "Category deleted successfully.",
                (int)AppSuccessCode.DELETE_RESOURCE_SUCCESSFULLY,
                _logger
            );
            return Ok(response);
        }
    }
}
