using System.ComponentModel.DataAnnotations;

namespace GoPress.Mvc.Areas.Customer.Models
{
    public class CreateSupportTicketViewModel
    {
        [Required(ErrorMessage = "Please enter your Order ID.")]
        [Range(1, int.MaxValue, ErrorMessage = "Please enter a valid Order ID.")]
        public int OrderId { get; set; }

        [Required(ErrorMessage = "Please enter the subject.")]
        [StringLength(200, ErrorMessage = "Subject cannot exceed 200 characters.")]
        public string Subject { get; set; }

        [Required(ErrorMessage = "Please describe your issue.")]
        [StringLength(2000, ErrorMessage = "Description cannot exceed 2000 characters.")]
        public string Description { get; set; }

        [Required(ErrorMessage = "Please select a category.")]
        [Range(1, 7, ErrorMessage = "Please select a valid category.")]
        public int Category { get; set; }
    }
}
