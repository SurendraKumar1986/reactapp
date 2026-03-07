using System.ComponentModel.DataAnnotations;

namespace Product.Microservice.Entities
{
    public class GroceryProduct
    {
        [Key]
        public int ProductId { get; set; }
        public string? ProductName { get; set; }
        public string? Description { get; set; }
        public decimal? Price { get; set; }
        public int Quantity { get; set; }
        public DateTime? CreatedDate { get; set; } = default(DateTime?);
        public int CategoryId { get; set; }
    }
}
