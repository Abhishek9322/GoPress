using GoPress.Domain.Entities;
using GoPress.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GoPress.Application.Interfaces.Repositories
{
    public interface IOrderRepository
    {
        Task<Order> CreateAsync(Order order);

        Task<Order?> GetByIdAsync(int id);

        Task<Order?> GetOrderDetailsbyAdmin(int orderId);
        Task<List<Order>> GetCustomerOrdersAsync(int customerId);

        Task<List<Order>> GetShopOrdersAsync(int shopOwnerId);

        Task<List<Order>> GetDeliveryOrdersAsync(int deliveryBoyId);

        Task<List<Order>> GetAllOrdersAsync();
        Task<List<Order>> GetReadyForDeliveryOrdersAsync(int deliveryBoyId);
        Task<List<Order>> GetAvailableOrdersAsync();
        Task<List<Order>> GetDeliveredOrdersByDeliveryBoyAsync(int deliveryBoyId);

        Task<List<Order>> GetCompletedOrdersByShopOwnerAsync(int shopOwnerId);


        Task<List<Order>> GetAllPendingOrdersByShopOwner(int shopOwnerId);
        Task<List<Order>> GetAllAcceptedOrderByShopowner(int ShopOwnerId);
        Task<List<Order>> GetRejectedOrdersByShopOwnerAsync( int shopOwnerId);

        Task<List<Order>> GetReadyForDeliveryByShopOwnerAsync(int shopOwnerId);
        Task<List<Order>> GetAllOutForDeliveryOrdersByShopOwner(int shopOwnerId);

        Task<List<Order>>GetAllOutForDeliveryOrdersByDeliveryBoy(int deliveryBoyId);
        Task<List<Order>> GetAllStartProcessingOrdersByShopOwner(int shopOwnerId);
        Task<List<Order>> GetAllAcceptedPickUpOrdersByDeliveryBoy(int deliveryBoyId);

        Task<List<Order>> GetAllPickUpComletedOrderByShopowner(int shopOwnerId);

        Task<List<Order>> GetAllPickeUpCompletedOrderByDeliveryBoy(int deliveryBoyid);

        Task<List<Order>> GetOrdersByStatusAsync(OrderStatusEnum orderStatus);

        Task<Order?> GetByIdForUpdateOrder(int id);


        Task<Order?> GetOrderForDeliveryOtpAsync(int orderId);
        void RemoveOrderItems(IEnumerable<OrderItem> orderItems);
        Task UpdateAsync(Order order);
        Task DeleteAsync(Order order);
    }
}
