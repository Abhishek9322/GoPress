namespace GoPress.Mvc.Areas.Customer.Models
{
    public class SupportCustomerMessageViewModel
    {
        public int Id { get; set; }

        public int SupportTicketId { get; set; }

        public int SenderId { get; set; }

        public string Message { get; set; }

        public bool IsAdmin { get; set; }

        public bool IsRead { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
