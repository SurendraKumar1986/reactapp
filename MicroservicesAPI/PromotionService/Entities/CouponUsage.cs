using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PromotionService.Entities
{
    public class CouponUsage
    {
        [Key]
        public int UsageId { get; set; }

        [Required]
        public int CouponId { get; set; }

        [Required]
        public int CustomerId { get; set; }

        [Required]
        public int OrderId { get; set; }

        public DateTime UsedDate { get; set; } = DateTime.UtcNow;

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal DiscountAmount { get; set; }

        // Navigation Property
        [ForeignKey(nameof(CouponId))]
        public virtual Coupon? Coupon { get; set; }
    }
}
