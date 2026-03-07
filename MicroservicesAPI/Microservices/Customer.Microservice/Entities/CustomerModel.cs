using System.ComponentModel.DataAnnotations;

namespace Customer.Microservice.Entities
{
    public class CustomerModel
    {
        [Key]
        public int CustomerId { get; set; }
        [Required]
        public string CustomerName { get; set; }
        public string Address { get; set; }
        public string MobileNumber { get; set; }
        public string Email { get; set; }
        public string Gender { get; set; }
        public int PinCode { get; set; }
    }
}
