using System.ComponentModel.DataAnnotations;
using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson;

namespace Order.Microservice.Entities
{
    public class OrderModel
    {

        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }= string.Empty;

        [BsonElement("orderId")]
        public int OrderId { get; set; } 

        [BsonElement("orderNumber")]
        public string OrderNumber { get; set; } = string.Empty;

        [BsonElement("customerId")]
        public int CustomerId { get; set; }

        [BsonElement("shippingAddressId")]
        public int ShippingAddressId { get; set; }

        [BsonElement("billingAddressId")]
        public int BillingAddressId { get; set; }

        [BsonElement("orderDate")]
        public DateTime OrderDate { get; set; } = DateTime.UtcNow;

        [BsonElement("status")]
        public string Status { get; set; } = "Pending";

        [BsonElement("subTotal")]
        [BsonRepresentation(BsonType.Decimal128)]
        public decimal SubTotal { get; set; }

        [BsonElement("discount")]
        [BsonRepresentation(BsonType.Decimal128)]
        public decimal Discount { get; set; }

        [BsonElement("tax")]
        [BsonRepresentation(BsonType.Decimal128)]
        public decimal Tax { get; set; }

        [BsonElement("shippingCharge")]
        [BsonRepresentation(BsonType.Decimal128)]
        public decimal ShippingCharge { get; set; }

        [BsonElement("grandTotal")]
        [BsonRepresentation(BsonType.Decimal128)]
        public decimal GrandTotal { get; set; }
    }
}
