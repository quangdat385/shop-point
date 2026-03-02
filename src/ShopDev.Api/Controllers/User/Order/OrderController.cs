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
    [Route("api/v1/client/orders")]
    [Authorize]
    public class OrderController : BaseApiController
    {
        private readonly IOrderService _orderService;
        private readonly ILogger<OrderController> _logger;
        public OrderController(
            IOrderService orderService,
            ILogger<OrderController> logger
        )
        {
            _orderService = orderService;
            _logger = logger;
        }
    }
}
