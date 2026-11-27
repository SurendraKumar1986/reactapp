using System.ComponentModel.DataAnnotations;

namespace Shipping.Microservice.Entities
{
    public class Shipment
    {
        [Key]
        public int ShipmentId { get; set; }

        [Required]
        public int OrderId { get; set; }

        [Required]
        public int WarehouseId { get; set; }

        [Required]
        [StringLength(100)]
        public string CourierName { get; set; } = string.Empty;

        [StringLength(100)]
        public string? TrackingNumber { get; set; }

        [Required]
        [StringLength(50)]
        public string ShippingStatus { get; set; } = "Pending";

        public DateTime? ShippedDate { get; set; }

        public DateTime? DeliveredDate { get; set; }
    }
}
