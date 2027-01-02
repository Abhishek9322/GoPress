using GoPress.Application.Features.DeliveryVerification.Command;
using GoPress.Application.Features.Orders.Responses;
using GoPress.Application.Interfaces.Repositories;
using GoPress.Application.Interfaces.Services;
using GoPress.Domain.Entities;
using GoPress.Domain.Enums;
using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GoPress.Application.Features.DeliveryVerification.CommandHndler
{
    public class GenerateDeliveryOtpCommandHandler : IRequestHandler<GenerateDeliveryOtpCommand, Response<string>>
    {
        private readonly IOrderRepository _orderRepository;
        private readonly IOtpGanraterRepository _otpGanraterRepository;
        private readonly ISmsService _smsService;
        private readonly IOrderDeliveryOtpRepository _orderDeliveryOtpRepository;
        private readonly IOtpService _otpService;
        private readonly ILogger<GenerateDeliveryOtpCommandHandler> _logger;
        public GenerateDeliveryOtpCommandHandler(IOrderRepository orderRepository, 
            IOtpGanraterRepository otpGanraterRepository, 
            ISmsService smsService,
            IOrderDeliveryOtpRepository orderDeliveryOtpRepository,
            IOtpService otpService,
            ILogger<GenerateDeliveryOtpCommandHandler> logger)
        {
            _orderRepository = orderRepository;
            _otpGanraterRepository = otpGanraterRepository;
            _smsService = smsService;
            _orderDeliveryOtpRepository = orderDeliveryOtpRepository;
            _otpService = otpService;
            _logger = logger;
        }
        public async Task<Response<string>> Handle(GenerateDeliveryOtpCommand request, CancellationToken cancellationToken)
        {
            var order = await _orderRepository.GetOrderForDeliveryOtpAsync(request.OrderId);
            if (order == null)
            {
                return new Response<string>("Order Not Found");
            }

            if (order.DeliveryBoyId != request.DeliveryBoyId)
            {
                return new Response<string>(
                    "You are not assigned to this order");
            }

            if (order.Status != OrderStatusEnum.OutForDelivery)
            {
                return new Response<string>(
                    "Order is not ready for delivery");
            }

            var mobileNumber = order.Customer?.PhoneNumber;

            if (string.IsNullOrWhiteSpace(mobileNumber))
            {
                return new Response<string>(
                    "Customer mobile number is not available");
            }
            var existingOtp = await _orderDeliveryOtpRepository
               .GetActiveOtpAsync(request.OrderId);

            if (existingOtp != null)
            {
                // Invalidate previous OTP
                existingOtp.ExpiryTime = DateTime.UtcNow;

                await _orderDeliveryOtpRepository.UpdateAsync(existingOtp);
            }

            // 6. Generate OTP
            var otp = _otpService.GenerateOtp();

            // 7. Hash OTP
            var otpHash = _otpService.HashOtp(otp);

            // 8. Create OTP entity
            var deliveryOtp = new OrderDeliveryotp
            {
                OrderId = request.OrderId,
                OtpHash = otpHash,
                CreatedAt = DateTime.UtcNow,
                ExpiryTime = DateTime.UtcNow.AddMinutes(5),
                FailedAttempts = 0,
                IsVerified = false
            };

            // 9. Save OTP hash
            await _orderDeliveryOtpRepository.AddAsync(deliveryOtp);

            // 10. Send OTP to customer
            try
            {
                var message =
                    $"Your GoPress delivery verification OTP is {otp}. " +
                    "It is valid for 5 minutes. Do not share it with anyone except your delivery representative.";

                await _smsService.SendSmsAsync(
                    mobileNumber,
                    message);
            }
            catch (Exception ex)
            {
                // Invalidate OTP if SMS sending fails
                deliveryOtp.ExpiryTime = DateTime.UtcNow;

                await _orderDeliveryOtpRepository.UpdateAsync(deliveryOtp);

                _logger.LogError(
                    ex,
                    "Failed to send delivery OTP for Order {OrderId}",
                    request.OrderId);

                return new Response<string>(
                    "Unable to send OTP. Please try again.");
            }

            _logger.LogInformation(
                "Delivery OTP generated and SMS requested for Order {OrderId}",
                request.OrderId);

            return new Response<string>(
                "Message",
                "Delivery OTP sent successfully to customer.");

        }
    }
}
