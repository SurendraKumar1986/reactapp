using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shipping.Microservice.Entities
{
    public class TrackingHistory
    {
        [Key]
        public int TrackingId { get; set; }

        [Required]
        public int ShipmentId { get; set; }

        [Required]
        [StringLength(50)]
        public string Status { get; set; } = string.Empty;

        [StringLength(200)]
        public string? Location { get; set; }

        [StringLength(500)]
        public string? Remarks { get; set; }

        [Required]
        public DateTime EventTime { get; set; } = DateTime.UtcNow;

        // Navigation Property
        [ForeignKey(nameof(ShipmentId))]
        public virtual Shipment? Shipment { get; set; }
    }
}
