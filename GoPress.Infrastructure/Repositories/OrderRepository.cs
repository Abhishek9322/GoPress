using GoPress.Application.Interfaces.Repositories;
using GoPress.Domain.Entities;
using GoPress.Domain.Enums;
using GoPress.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GoPress.Infrastructure.Repositories
{
    public class OrderRepository : IOrderRepository
    {
        private readonly ApplicationDbContext _context;
        public OrderRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<Order> CreateAsync(Order order)
        {
            await _context.Orders.AddAsync(order);

            await _context.SaveChangesAsync();   

            return order;
        }

        public async Task<List<Order>> GetAllOrdersAsync()
        {
            return await _context.Orders
                .Include(x=>x.ShopOwner)
                .Include(x=>x.DeliveryBoy)
                .Include(x=>x.Customer)
                 .Include(x => x.OrderItems)
                 .AsNoTracking()
                 .ToListAsync();
        }

        public async Task<Order?> GetByIdAsync(int orderId)
        {
            return await _context.Orders
                .Include(x => x.Customer)
                .Include(x => x.ShopOwner)
                .Include(x=>x.DeliveryBoy)
                .Include(x => x.OrderItems)
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == orderId);
        }

        public async Task<Order?> GetOrderDetailsbyAdmin(int orderId)
        {
            return await _context.Orders
                  .Include(x => x.Customer)
                  .Include(x => x.ShopOwner)
                  .Include(x => x.DeliveryBoy)
                  .Include(x => x.OrderItems)
                  .AsNoTracking()
                  .FirstOrDefaultAsync(x => x.Id == orderId);
        }
        public async Task<List<Order>> GetCustomerOrdersAsync(int customerId)
        {
            return await _context.Orders
                .Include(x => x.OrderItems)
                .Where(x => x.CustomerId == customerId)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<List<Order>> GetDeliveryOrdersAsync(int deliveryBoyId)   //Get Avlabal order All not selected by any other devlivry boy 
        {
            return await _context.Orders
                .Include(x => x.OrderItems)
                .Where(x => x.DeliveryBoyId == deliveryBoyId)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<List<Order>> GetShopOrdersAsync(int shopOwnerId)
        {
            return await _context.Orders
               .Include(x => x.OrderItems)
               .Where(x => x.ShopOwnerId == shopOwnerId)
               .AsNoTracking()
               .ToListAsync();
        }


        public async Task UpdateAsync(Order order)
        {
           _context.Orders.Update(order);

            await _context.SaveChangesAsync();
        }
        public async Task DeleteAsync(Order order)
        {
            _context.Orders.Remove(order);

            await _context.SaveChangesAsync();
        }

        public async Task<List<Order>> GetAvailableOrdersAsync()   //Acceptd By shopowner too see the d boy 
        {
            return await _context.Orders
                 .Include(o => o.Customer)
                 .Include(o => o.ShopOwner)
                 .ThenInclude(o => o.ShopOwnerProfile)
                 .Where(x =>x.Status == OrderStatusEnum.Accepted && x.DeliveryBoyId == null)
                 .AsNoTracking()
                 .ToListAsync();
        }

      

        public async Task<List<Order>> GetReadyForDeliveryOrdersAsync(int deliveryBoyId)
        {
           return await _context.Orders
                .Include(x=>x.Customer)
                .Where(x => x.Status == OrderStatusEnum.ReadyForDelivery && x.DeliveryBoyId == deliveryBoyId)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<List<Order>> GetDeliveredOrdersByDeliveryBoyAsync(int deliveryBoyId)
        {
            return await _context.Orders
                                 .Include(x => x.Customer)
                                 .Include(x => x.ShopOwner)
                                 .ThenInclude(x => x.ShopOwnerProfile)
                                 .Where(x =>
                                        x.DeliveryBoyId == deliveryBoyId &&
                                        x.Status == OrderStatusEnum.Delivered)
                                 .OrderByDescending(x => x.CreatedAt)
                                 .AsNoTracking()
                                 .ToListAsync();
        }

        public async Task<List<Order>> GetCompletedOrdersByShopOwnerAsync(int shopOwnerId)
        {
                    return await _context.Orders
                                         .Include(x => x.Customer)
                                         .Where(x =>
                                                x.ShopOwnerId == shopOwnerId &&
                                                x.Status == OrderStatusEnum.Delivered)
                                         .AsNoTracking()
                                         .ToListAsync();
        }


        public async Task<List<Order>> GetAllPendingOrdersByShopOwner(int shopOwnerId)
        {
            return await _context.Orders
                 .Include(x => x.Customer)
                 .Where(x => x.ShopOwnerId == shopOwnerId && x.Status == OrderStatusEnum.Pending)
                 .AsNoTracking()
                 .ToListAsync();
        }

        public async Task<List<Order>> GetAllAcceptedOrderByShopowner(int ShopOwnerId)
        {
            return await _context.Orders
                                 .Include(x => x.Customer)
                                 .Where(x =>
                                         x.ShopOwnerId == ShopOwnerId &&
                                         x.Status == OrderStatusEnum.Accepted)
                                 .AsNoTracking()
                                 .ToListAsync();
        }




        public async Task<List<Order>> GetRejectedOrdersByShopOwnerAsync(int shopOwnerId)
        {
            return await _context.Orders
                                 .Include(x => x.Customer)
                                   .Where(x =>
                                   x.ShopOwnerId == shopOwnerId &&
                                      x.Status == OrderStatusEnum.Rejected)
                                   .AsNoTracking()
                                 .ToListAsync();
        }

        public async Task<List<Order>> GetReadyForDeliveryByShopOwnerAsync(int shopOwnerId)
        {
            return await _context.Orders
                   .Include(x => x.Customer)
                   .Where(x =>x.ShopOwnerId == shopOwnerId &&x.Status == OrderStatusEnum.ReadyForDelivery)
                   .AsNoTracking()
                   .ToListAsync();
        }

        public async Task<List<Order>> GetAllOutForDeliveryOrdersByShopOwner(int shopOwnerId)
        {
            return await _context.Orders
                 .Include(x => x.Customer)
                 .Where(x => x.ShopOwnerId == shopOwnerId && x.Status == OrderStatusEnum.OutForDelivery)
                 .AsNoTracking()
                 .ToListAsync();
        }

        public async Task<List<Order>> GetAllOutForDeliveryOrdersByDeliveryBoy(int deliveryBoyId)
        {
          return await _context.Orders
                .Include(x => x.Customer)
                .Where(x => x.DeliveryBoyId == deliveryBoyId && x.Status == OrderStatusEnum.OutForDelivery)
                .AsNoTracking()
                .ToListAsync();
        }

        //Admin order manage by status at one point 
        public async Task<List<Order>> GetOrdersByStatusAsync(OrderStatusEnum orderStatus)
        {
           return await _context.Orders
                .Include(x=>x.Customer)
                .Include(x => x.ShopOwner)
                .Include(x=>x.DeliveryBoy)
                .Include(x=>x.OrderItems)
                .Where(x=>x.Status == orderStatus)
                .OrderByDescending(x=>x.CreatedAt)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Order?> GetByIdForUpdateOrder(int id)
        {
            return await _context.Orders
                 .Include(x => x.OrderItems)
                 .FirstOrDefaultAsync(x => x.Id == id);
                
        }

        public void RemoveOrderItems(IEnumerable<OrderItem> orderItems)
        {
            _context.OrderItems.RemoveRange(orderItems);
        }

        public async Task<List<Order>> GetAllAcceptedPickUpOrdersByDeliveryBoy(int deliveryBoyId)
        {
            return await _context.Orders
                 .Include(c => c.Customer)
                 .Include(c => c.ShopOwner)
                 .ThenInclude(c => c.ShopOwnerProfile)
                 .Where(c => c.Status == OrderStatusEnum.PickupAssigned && c.DeliveryBoyId == deliveryBoyId)
                 .AsNoTracking()
                 .ToListAsync();
                
        }

        public async Task<List<Order>> GetAllPickUpComletedOrderByShopowner(int shopOwnerId)
        {
            return await _context.Orders
                .Include(x => x.Customer)
                .Include(x=>x.OrderItems)
                .Include(x => x.DeliveryBoy)
                .ThenInclude(x => x.DeliveryBoyProfile)
                .Where(x => x.Status == OrderStatusEnum.PickedUp && x.ShopOwnerId == shopOwnerId)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<List<Order>> GetAllStartProcessingOrdersByShopOwner(int shopOwnerId)
        {
            return await _context.Orders
                .Include(x => x.Customer)
                .Include(x=>x.OrderItems)
                .Include(x=>x.DeliveryBoy)
                .ThenInclude(x=>x.DeliveryBoyProfile)
                .Where(x => x.Status == OrderStatusEnum.Processing && x.ShopOwnerId == shopOwnerId)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<List<Order>> GetAllPickeUpCompletedOrderByDeliveryBoy(int deliveryBoyid)
        {
            return await _context.Orders
                .Include(x => x.Customer)
                .Include(x => x.OrderItems)
                .Include(x => x.DeliveryBoy)
                .ThenInclude(x => x.DeliveryBoyProfile)
                .Where(x => x.Status == OrderStatusEnum.PickedUp && deliveryBoyid == deliveryBoyid)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Order?> GetOrderForDeliveryOtpAsync(int orderId)
        {
           return await _context.Orders
                .Include(x=>x.Customer)
                .FirstOrDefaultAsync(x=>x.Id== orderId);
        }
    }
}
