using GoPress.Application.Comman.Caching;
using GoPress.Application.Features.DeliveryVerification.Command;
using GoPress.Application.Features.Orders.Responses;
using GoPress.Application.Interfaces.Caching;
using GoPress.Application.Interfaces.Repositories;
using GoPress.Application.Interfaces.Services;
using GoPress.Domain.Enums;
using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GoPress.Application.Features.DeliveryVerification.CommandHndler
{
    public class VerifyDeliveryOtpCommandHandler : IRequestHandler<VerifyDeliveryOtpCommand, Response<string>>
    {
        private readonly IOrderRepository _orderRepository;
        private readonly IOrderDeliveryOtpRepository _otpRepository;
        private readonly IOtpService _otpService;
        private readonly ICacheService _cacheService;
        private readonly ILogger<VerifyDeliveryOtpCommandHandler> _logger;

        public VerifyDeliveryOtpCommandHandler(
            IOrderRepository orderRepository,
            IOrderDeliveryOtpRepository otpRepository,
            IOtpService otpService,
            ICacheService cacheService,
            ILogger<VerifyDeliveryOtpCommandHandler> logger)
        {
            _orderRepository = orderRepository;
            _otpRepository = otpRepository;
            _otpService = otpService;
            _cacheService = cacheService;
            _logger = logger;
        }
        public async Task<Response<string>> Handle(VerifyDeliveryOtpCommand request, CancellationToken cancellationToken)
        {
            var order = await _orderRepository.GetOrderForDeliveryOtpAsync(request.orderId);

            if(order==null)
            {
                return new Response<string>("Order not found");
            }

            if(order.DeliveryBoyId!=request.DeliveryBoyId)
            {
                return new Response<string>("You are not assigned to this order");
            }

            if(order.Status!=OrderStatusEnum.OutForDelivery)
            {
                return new Response<string>("Order is not out for delivery");
            }

            var activeOtp=await _otpRepository.GetActiveOtpAsync(request.orderId);

            if(activeOtp==null)
            {
                return new Response<string>("No active OTP found for this order.Please generate a new OTP");
            }

            if(activeOtp.FailedAttempts>=5)
            {
                return new Response<string>("Maximum failed attempts reached. Please generate a new OTP");
            }

            if(!_otpService.VerifyOtp(request.Otp, activeOtp.OtpHash))
            {
                activeOtp.FailedAttempts++;
                await _otpRepository.UpdateAsync(activeOtp);

                _logger.LogWarning(
                    "Invalid delivery OTP attempt for Order {OrderId}",
                    request.orderId);
                return new Response<string>("Invalid OTP.");
            }

            activeOtp.IsVerified=true;
            activeOtp.VerifiedAt=DateTime.UtcNow;

            order.Status=OrderStatusEnum.Delivered;
            order.DeliveryDate=DateTime.UtcNow;

            await _otpRepository.UpdateAsync(activeOtp);

            await _orderRepository.UpdateAsync(order);

            await _cacheService.RemoveAsync(CacheKeys.AdminDashboard);
            await _cacheService.RemoveAsync(CacheKeys.ShopOwnerDashboard);
            await _cacheService.RemoveAsync(CacheKeys.DeliveryBoyDashboard);
            await _cacheService.RemoveAsync(CacheKeys.CustomerDashboard);

            _logger.LogInformation(
               "Order {OrderId} successfully delivered by DeliveryBoy {DeliveryBoyId}",
               request.orderId,
               request.DeliveryBoyId);

            return new Response<string>("Message","OTP verified. Order delivered successfully.");
        }
    }
}
