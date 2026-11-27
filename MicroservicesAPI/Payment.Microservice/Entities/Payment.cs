using System.ComponentModel.DataAnnotations;

namespace Payment.Microservice.Entities
{
    public class Payment
    {
        [Key]
        public int PaymentId { get; set; }

        [Required]
        public int OrderId { get; set; }

        [Required]
        public int CustomerId { get; set; }

        [Required]
        [StringLength(50)]
        public string PaymentMethod { get; set; } = string.Empty;

        [Required]
        public decimal Amount { get; set; }

        [Required]
        [StringLength(10)]
        public string Currency { get; set; } = "INR";

        [Required]
        [StringLength(50)]
        public string PaymentStatus { get; set; } = "Pending";

        [StringLength(100)]
        public string? TransactionId { get; set; }

        public DateTime? PaidDate { get; set; }
        public virtual ICollection<Refund> Refunds { get; set; } = new List<Refund>();
    }
}
