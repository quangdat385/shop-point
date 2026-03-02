namespace ShopDev.Application.Services
{

    using ShopDev.Application.Interfaces;
    using ShopDev.Application.Models;
    using ShopDev.Application.Exceptions;
    using ShopDev.Domain.Entities;
    using System;
    using ShopDev.Application.Utils;
    using System.Collections.Generic;
    using System.Threading;
    using System.Threading.Tasks;
    using ShopDev.Application.Shared;
    using ShopDev.Application.Mapper;
    using System.Linq;
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _orderRepository;
        private readonly IOrderItemRepository _orderItemRepository;
        private readonly ICartRepository _cartRepository;
        private readonly ICartItemRepository _cartItemRepository;
        private readonly IProductService _productService;
        private readonly IUserService _userService;
        private readonly IShopService _shopService;
        public OrderService(

            IOrderRepository orderRepository,
            IOrderItemRepository orderItemRepository,
            ICartRepository cartRepository,
            ICartItemRepository cartItemRepository,
            IProductService productService,
            IUserService userService,
            IShopService shopService)
        {
            _orderRepository = orderRepository;
            _orderItemRepository = orderItemRepository;
            _cartRepository = cartRepository;
            _cartItemRepository = cartItemRepository;
            _productService = productService;
            _userService = userService;
            _shopService = shopService;
        }
        #region
        public async Task<CartResponse> CheckCartExsitAsync(long cartId, bool isCheckedOut, CancellationToken cancellationToken = default)
        {
            var cart = await _cartRepository.GetCartByIdAsync(cartId, cancellationToken);
            if (cart == null || cart.IsCheckedOut != isCheckedOut)
            {
                throw new AppValidationException("Cart not found", AppErrorCode.NOT_FOUND, 404);
            }
            var cartResponse = ToCartResponseMapper.ToCartResponse(cart);
            return cartResponse;
        }
        #endregion
    }
}
