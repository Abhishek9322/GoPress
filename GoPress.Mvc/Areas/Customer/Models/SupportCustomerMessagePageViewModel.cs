namespace GoPress.Mvc.Areas.Customer.Models
{
    public class SupportCustomerMessagePageViewModel
    {
        public int TicketId { get; set; }

        public List<SupportCustomerMessageViewModel> Messages { get; set; }
            = new();

        public SendSupportCustomerMessageViewModel NewMessage { get; set; }
            = new();
    }
}
