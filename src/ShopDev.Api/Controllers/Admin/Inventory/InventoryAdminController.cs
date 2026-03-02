namespace ShopDev.Api.Controllers.Admin
{
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.Authorization;
    using ShopDev.Application.Interfaces;
    using ShopDev.Application.Models;
    using ShopDev.Api.DTOs;
    using Microsoft.Extensions.Logging;
    using ShopDev.Application.Shared;
    using ShopDev.Domain.Entities;
    using ShopDev.Application.Utils;

    [ApiController]
    [Route("api/v1/admin/inventories")]
    [Authorize]
    public class InventoryAdminController : BaseApiController
    {
        private readonly IInventoryService _inventoryService;
        private readonly ILogger<InventoryAdminController> _logger;
        public InventoryAdminController(
            IInventoryService inventoryService,
            ILogger<InventoryAdminController> logger
        )
        {
            _inventoryService = inventoryService;
            _logger = logger;
        }
        [Authorize(Policy = "RequireShopOwner")]
        [ProducesResponseType(typeof(SuccessResponse<InventoryResponse, InventoryAdminController>), 200)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 400)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 401)]
        [HttpGet("inventory/get-by-product-sku-shop-id/{productId}/{shopId}/{skuId}")]
        public async Task<IActionResult> GetInventoryByProductShopSku(
            [FromRoute] long productId,
            [FromRoute] long shopId,
            [FromRoute] long skuId
        )
        {
            _logger.LogInformation("Get inventory by productId: {ProductId}, shopId: {ShopId}, skuId: {SkuId}", productId, shopId, skuId);
            var isAdmin = true;
            var result = await _inventoryService.GetInventoryByProductSkuShopAsync(
                isAdmin: isAdmin,
                productId: productId,
                skuId: skuId,
                shopId: shopId
            );
            var response = new SuccessResponse<InventoryResponse, InventoryAdminController>(
                result,
                "Inventories found successfully",
                (int)AppSuccessCode.GET_RESOURCE_SUCCESSFULLY,
                _logger);
            return Ok(response);
        }
        [Authorize(Policy = "RequireShopOwner")]
        [ProducesResponseType(typeof(SuccessResponse<InventoryResponse, InventoryController>), 200)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 400)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 401)]
        [HttpGet("inventory/get-by-id/{inventoryId}")]
        public async Task<IActionResult> GetInventoryByInventoryId(
            [FromRoute] long inventoryId
        )
        {
            var result = await _inventoryService.GetInventoryByIdAsync(
                inventoryId: inventoryId
            );
            var response = new SuccessResponse<InventoryResponse, InventoryAdminController>(
                result,
                "Inventories found successfully",
                (int)AppSuccessCode.GET_RESOURCE_SUCCESSFULLY,
                _logger);
            return Ok(response);
        }
        [Authorize(Policy = "RequireShopOwner")]
        [ProducesResponseType(typeof(SuccessResponse<InventoryResponse, InventoryAdminController>), 200)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 400)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 401)]
        [HttpGet("inventory/check-inventory-exist/{inventoryId}")]
        public async Task<IActionResult> CheckInventoryExist(
            [FromRoute] long inventoryId
        )
        {
            var result = await _inventoryService.CheckInventoryExist(
                inventoryId: inventoryId
            );
            var response = new SuccessResponse<InventoryResponse, InventoryAdminController>(
                result,
                "Inventories found successfully",
                (int)AppSuccessCode.GET_RESOURCE_SUCCESSFULLY,
                _logger);
            return Ok(response);
        }

    }
}
