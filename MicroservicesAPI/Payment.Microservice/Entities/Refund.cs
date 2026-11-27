using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Payment.Microservice.Entities
{
    public class Refund
    {
        [Key]
        public int RefundId { get; set; }

        [Required]
        public int PaymentId { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal RefundAmount { get; set; }

        [StringLength(500)]
        public string? Reason { get; set; }

        [Required]
        [StringLength(50)]
        public string RefundStatus { get; set; } = "Pending";

        public DateTime? RefundDate { get; set; }

        // Navigation Property
        [ForeignKey(nameof(PaymentId))]
        public virtual Payment? Payment { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedDate { get; set; }
    }
}
