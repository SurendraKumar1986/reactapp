using System.ComponentModel.DataAnnotations;

namespace Product.Microservice.Entities
{
    public class GroceryCategory
    {
        [Key]
        public int CategoryId { get; set; }
        [Required]
        public string CategoryName { get; set; }
    }
}
