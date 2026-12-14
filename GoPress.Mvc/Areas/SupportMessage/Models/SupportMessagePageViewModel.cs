namespace GoPress.Mvc.Areas.SupportMessage.Models
{
    public class SupportMessagePageViewModel
    {
        public int TicketId { get; set; }

        public List<SupportMessageViewModel> Messages { get; set; }
            = new();

        public SendSupportMessageViewModel NewMessage { get; set; }
            = new();
    }
}
