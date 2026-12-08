using System.ComponentModel.DataAnnotations;

namespace GoPress.Mvc.Areas.Admin.Models
{
    public class UpdateSupportTicketStatusViewModel
    {
        public int TicketId { get; set; }

        [Required]
        public SupportTicketStatusEnumViewModel Status { get; set; }

        public string? AdminRemark { get; set; }
    }

}
