using GoPress.Domain.Entities;

namespace GoPress.Application.Interfaces.Repositories
{
    public interface IOrderDeliveryOtpRepository
    {
        Task<OrderDeliveryotp?> GetActiveOtpAsync(int orderId);

        Task AddAsync(OrderDeliveryotp otp);

        Task UpdateAsync(OrderDeliveryotp otp);
    }

}
