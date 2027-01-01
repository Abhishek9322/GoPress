using GoPress.Application.Interfaces.Repositories;
using GoPress.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GoPress.Infrastructure.Repositories
{
    public class OrderDeliveryOtpRepository : IOrderDeliveryOtpRepository
    {
        public OrderDeliveryOtpRepository()
        {
            
        }
        public Task AddAsync(OrderDeliveryotp otp)
        {
            throw new NotImplementedException();
        }

        public Task<OrderDeliveryotp?> GetActiveOtpAsync(int orderId)
        {
            throw new NotImplementedException();
        }

        public Task UpdateAsync(OrderDeliveryotp otp)
        {
            throw new NotImplementedException();
        }
    }
}
