using GoPress.Mvc.Areas.Customer.Models;
using System.ComponentModel.DataAnnotations;

namespace GoPress.Mvc.Areas.Admin.Models
{
    public class AdminSupportTicketViewModel
    {
        public int Id { get; set; }

        [Display(Name = "Ticket Number")]
        [StringLength(50, ErrorMessage = "Ticket number cannot exceed 50 characters.")]
        public string? TicketNumber { get; set; }

        [Required(ErrorMessage = "Please select an order.")]
        [Range(1, int.MaxValue, ErrorMessage = "Please select a valid order.")]
        [Display(Name = "Order")]
        public int OrderId { get; set; }

        [Required(ErrorMessage = "Please enter the subject.")]
        [StringLength(100, MinimumLength = 5,
            ErrorMessage = "Subject must be between 5 and 100 characters.")]
        [Display(Name = "Subject")]
        public string Subject { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please enter the description.")]
        [StringLength(1000, MinimumLength = 10,
            ErrorMessage = "Description must be between 10 and 1000 characters.")]
        [Display(Name = "Description")]
        public string Description { get; set; } = string.Empty;

        [Display(Name = "Category")]
        public SupportCategoryEnum Category { get; set; }

        [Display(Name = "Status")]
        public SupportTicketStatusEnumViewModel Status { get; set; }

        [Display(Name = "Priority")]
        public SupportPriorityEnum Priority { get; set; }

        [Display(Name = "Assigned Admin")]
        public int? AssignedAdminId { get; set; }

        [Display(Name = "Created At")]
        public DateTime CreatedAt { get; set; }

        [Display(Name = "Resolved At")]
        public DateTime? ResolvedAt { get; set; }

        [Display(Name = "Closed At")]
        public DateTime? ClosedAt { get; set; }
    }

}
