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
    [Route("api/v1/client/products")]
    [Authorize]
    public class ProductController : BaseApiController
    {
        private readonly IProductService _productService;
        private readonly ILogger<ProductController> _logger;
        public ProductController(
            IProductService productService,
            ILogger<ProductController> logger
        )
        {
            _productService = productService;
            _logger = logger;
        }
        // category endpoint
        [AllowAnonymous]
        [ProducesResponseType(typeof(SuccessResponse<CategoryResponse, ProductController>), 200)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 400)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 404)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 500)]
        [HttpGet("category/get-by-id/{id}")]
        public async Task<IActionResult> GetProductsByCategoryId(
            [FromRoute] int id,
            [FromQuery] bool isActive = false
            )
        {
            var category = await _productService.GetCategoryByIdAsync(id, false, isActive);
            var response = new SuccessResponse<CategoryResponse, ProductController>(
                category,
                "Category retrieved successfully.",
                (int)AppSuccessCode.GET_RESOURCE_SUCCESSFULLY,
                _logger
            );
            return Ok(response);
        }
        [AllowAnonymous]
        [ProducesResponseType(typeof(SuccessResponse<PaginationResponse<CategoryResponse>, ProductController>), 200)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 400)]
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
            var response = new SuccessResponse<PaginationResponse<CategoryResponse>, ProductController>(
                categories,
                "Categories retrieved successfully.",
                (int)AppSuccessCode.GET_RESOURCE_SUCCESSFULLY,
                _logger
            );
            return Ok(response);
        }
        [AllowAnonymous]
        [ProducesResponseType(typeof(SuccessResponse<PaginationResponse<SdProductResponse>, ProductController>), 200)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 400)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 404)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 500)]
        [HttpGet("product/get-products-by-category-id/{id}")]
        public async Task<IActionResult> GetProductsByCategoryId(
            [FromRoute] int id,
            [FromQuery] int page = 1,
            [FromQuery] int limit = 50,
            [FromQuery] string Field = "Id",
            [FromQuery] string Order = "desc"
            )
        {
            SortByRequest sort = new SortByRequest
            {
                Field = Field,
                Order = Order
            };
            var products = await _productService.GetProductsByCategoryIdAsync(id,sort, page, limit);
            var response = new SuccessResponse<PaginationResponse<SdProductResponse>, ProductController>(
                products,
                "Products retrieved successfully.",
                (int)AppSuccessCode.GET_RESOURCE_SUCCESSFULLY,
                _logger
            );
            return Ok(response);
        }
        [Authorize(Roles = "User")]
        [ProducesResponseType(typeof(SuccessResponse<SdProductResponse, ProductController>), 200)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 400)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 404)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 500)]
        [HttpGet("product/get-product-by-id/{id}")]
        public async Task<IActionResult> GetProductById(
            [FromRoute] int id
            )
        {
            var product = await _productService.GetProductByIdAsync(id,false);
            var response = new SuccessResponse<SdProductResponse, ProductController>(
                product,
                "Get Product Successfully",
                (int)AppSuccessCode.GET_RESOURCE_SUCCESSFULLY,
                _logger
            );
            return Ok(response);
        }
        [AllowAnonymous]
        [ProducesResponseType(typeof(SuccessResponse<PaginationResponse<SdProductResponse>, ProductController>), 200)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 400)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 404)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 500)]
        [HttpGet("product/get-all-products")]
        public async Task<IActionResult> GetAllProductAsync(
           [FromQuery] int page = 1,
           [FromQuery] int limit = 50,
           [FromQuery] string Field = "Id",
           [FromQuery] string Order = "desc"
           )
        {
            SortByRequest sort = new SortByRequest
            {
                Field = Field,
                Order = Order
            };
            byte product_status = 1;
            bool is_deleted = false;
            var products = await _productService.GetAllProductAsync(product_status, is_deleted, sort, page, limit);
            var response = new SuccessResponse<PaginationResponse<SdProductResponse>, ProductController>(
                products,
                "Products retrieved successfully.",
                (int)AppSuccessCode.GET_RESOURCE_SUCCESSFULLY,
                _logger
            );
            return Ok(response);
        }
        [AllowAnonymous]
        [ProducesResponseType(typeof(SuccessResponse<PaginationResponse<SdProductResponse>, ProductController>), 200)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 400)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 404)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 500)]
        [HttpGet("product/search-products")]
        public async Task<IActionResult> GetAllProductAsync(
           [FromQuery] int page = 1,
           [FromQuery] int limit = 50,
           [FromQuery] string Field = "Id",
           [FromQuery] string Order = "desc",
           [FromQuery] string? CategoryName = null,
           [FromQuery] string? ProductName  = null,
           [FromQuery] string? ProductBrand = null,
           [FromQuery] string? RangePrice = null,
           [FromQuery] string? LocationCity = null,
           [FromQuery] int? Rating = null


           )
        {
            List<SearchByRequest> search = new List<SearchByRequest>();
            if (!string.IsNullOrEmpty(CategoryName))
            {
                SearchByRequest categorySearch = new SearchByRequest
                {
                    Field = "Category.Name",
                    Value = CategoryName
                };
                search.Add(categorySearch);
            }
            if (!string.IsNullOrEmpty(ProductName))
            {
                SearchByRequest productSearch = new SearchByRequest
                {
                    Field = "ProductName",
                    Value = ProductName
                };
                search.Add(productSearch);
            }
            if (!string.IsNullOrEmpty(ProductBrand))
            {
                SearchByRequest brandSearch = new SearchByRequest
                {
                    Field = "Brand.Name",
                    Value = ProductBrand
                };
                search.Add(brandSearch);
            }
            if (!string.IsNullOrEmpty(RangePrice))
                {
                SearchByRequest rangePriceSearch = new SearchByRequest
                {
                    Field = "Range.Price",
                    Value = RangePrice
                };
                search.Add(rangePriceSearch);
            }
            if (!string.IsNullOrEmpty(LocationCity))
            {
                SearchByRequest locationSearch = new SearchByRequest
                {
                    Field = "Location",
                    Value = LocationCity
                };
                search.Add(locationSearch);
            }
            if (Rating.HasValue)
            {
                SearchByRequest ratingSearch = new SearchByRequest
                {
                    Field = "Rating",
                    Value = Rating.Value.ToString()
                };
                search.Add(ratingSearch);
            }
            SortByRequest sort = new SortByRequest
            {
                Field = Field,
                Order = Order
            };
            byte product_status = 1;
            bool is_deleted = false;
            var products = await _productService.SearchProductAsync(is_deleted, product_status, search.ToArray(), sort, page, limit);
            var response = new SuccessResponse<PaginationResponse<SdProductResponse>, ProductController>(
                products,
                "Products retrieved successfully.",
                (int)AppSuccessCode.GET_RESOURCE_SUCCESSFULLY,
                _logger
            );
            return Ok(response);
        }
    }
}
