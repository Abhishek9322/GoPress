using System.ComponentModel.DataAnnotations;

namespace GoPress.Mvc.Areas.SupportMessage.Models
{
    public class SendSupportMessageViewModel
    {
        public int SupportTicketId { get; set; }

        [Required(ErrorMessage = "Please enter a message.")]
        [StringLength(1000, ErrorMessage = "Message cannot exceed 1000 characters.")]
        public string Message { get; set; }
    }
}
