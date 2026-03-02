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
    using ShopDev.Application.Utils;

    [ApiController]
    [Route("api/v1/client/inventories")]
    [Authorize]
    public class InventoryController : BaseApiController
    {
        private readonly IInventoryService _inventoryService;
        private readonly ILogger<InventoryController> _logger;
        public InventoryController(
            IInventoryService inventoryService,
            ILogger<InventoryController> logger
        )
        {
            _inventoryService = inventoryService;
            _logger = logger;
        }
        [Authorize(Policy = "RequireCustomer")]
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
            var response = new SuccessResponse<InventoryResponse, InventoryController>(
                result,
                "Inventories found successfully",
                (int)AppSuccessCode.GET_RESOURCE_SUCCESSFULLY,
                _logger);
            return Ok(response);
        }
    }
}
