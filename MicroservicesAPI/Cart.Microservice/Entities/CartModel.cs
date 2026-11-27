using System.ComponentModel.DataAnnotations;

namespace Cart.Microservice.Entities
{
    public class CartModel
    {
        [Key]
        public int CartId { get; set; }

        [Required]
        public int CustomerId { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

        public DateTime? UpdatedDate { get; set; }

        [Required]
        [StringLength(50)]
        public string Status { get; set; } = "Active";

        // Navigation Property
        public virtual ICollection<CartItem> CartItems { get; set; } = new List<CartItem>();
    }
}
