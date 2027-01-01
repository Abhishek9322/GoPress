using GoPress.Domain.Common;

namespace GoPress.Domain.Entities
{
    public class OrderDeliveryotp:BaseEntity
    {
        public int OrderId { get; set; }

        public string OtpHash { get; set; }

        public DateTime ExpiryTime { get; set; }

        public int FailedAttempts { get; set; } = 0;

        public bool IsVerified { get; set; } = false;

        public DateTime CreatedAt { get; set; }

        public DateTime? VerifiedAt { get; set; }

        // Navigation property
        public Order Order { get; set; }
    }
}
