namespace GoPress.Mvc.Areas.SupportMessage.Models
{
    public class SupportMessageViewModel
    {
        public int Id { get; set; }

        public int SupportTicketId { get; set; }

        public string SenderId { get; set; }

        public string Message { get; set; }

        public bool IsAdmin { get; set; }

        public bool IsRead { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
