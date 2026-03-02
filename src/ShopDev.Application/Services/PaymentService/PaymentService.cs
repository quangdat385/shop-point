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
    public class PaymentService : IPaymentService
    {
        private readonly IPaymentRepository _paymentRepository;
        private readonly ITransactionRepository _transactionRepository;
        private readonly IOrderService _orderService;
        private readonly IUserService _userService;
        private readonly IShopService _shopService;
        private readonly IProductService _productService;
        public PaymentService(
            IPaymentRepository paymentRepository,
            ITransactionRepository transactionRepository,
            IOrderService orderService,
            IUserService userService,
            IShopService shopService,
            IProductService productService)
        {
            _paymentRepository = paymentRepository;
            _transactionRepository = transactionRepository;
            _orderService = orderService;
            _userService = userService;
            _shopService = shopService;
            _productService = productService;
        }
    }
}
