using GoPress.Application.Interfaces.Repositories;
using GoPress.Domain.Entities;
using GoPress.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GoPress.Infrastructure.Repositories
{
    public class OrderDeliveryOtpRepository : IOrderDeliveryOtpRepository
    {
        private readonly ApplicationDbContext _context; 
        public OrderDeliveryOtpRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task AddAsync(OrderDeliveryotp otp)
        {
            await _context.OrderDeliveryotps.AddAsync(otp);
            await _context.SaveChangesAsync();
        }

        public async Task<OrderDeliveryotp?> GetActiveOtpAsync(int orderId)
        {
           return await _context.OrderDeliveryotps
                .Where(o=>o.OrderId == orderId &&! o.IsVerified&&o.ExpiryTime > DateTime.UtcNow)
                .OrderByDescending(o => o.CreatedAt)
                .FirstOrDefaultAsync();
        }

        public async Task UpdateAsync(OrderDeliveryotp otp)
        {
            _context.OrderDeliveryotps.Update(otp);
            await _context.SaveChangesAsync();
        }
    }
}
