using GoPress.Domain.Entities;
using GoPress.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GoPress.Application.Interfaces.Repositories
{
    public interface ISupportTicketRepository
    {
        Task<ApplicationUser?> GetActiveAdminAsync();

        Task<SupportTicket> CreateSupportTicketAsync(SupportTicket supportTicket);

        Task<SupportMessage> CreateSupportMessageAsync(SupportMessage supportMessage);

        Task<List<SupportMessage>> GetMessagesByTicketIdAsync(int ticketId);
        Task<SupportTicket?> GetSupportTicketByIdAsync(int ticketId);

        Task<List<SupportTicket>> GetByOrderIdAsync(int orderId);

        Task<Order?> GetCustomerOrderForSupportAsync(int orderId, int customerId);

        Task<List<SupportTicket>> GetByCustomerIdAsync(int customerId);

        Task<List<SupportTicket>> GetAllSupportTicketAsync();
        Task<SupportTicket?> GetCustomerTicketByIdAsync(int customerId, int ticketId);

        Task<SupportTicket?> GetSupportTicketByidAdmin(int adminId,int ticketId);

        Task<List<SupportTicket>> GetByStatusAsyns(SupportTicketStatusEnum status);

        Task UpdateAsync(SupportTicket ticket);

        Task DeleteAsync(SupportTicket ticket);

    }
}
