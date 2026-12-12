using System.ComponentModel.DataAnnotations;

namespace CarRental.Models
{
    public class Payment
    {
        [Key]
        public int PaymentId { get; set; }
        public int RentalId { get; set; }
        public Rental? Rental { get; set; }
        public decimal Amount { get; set; }
        public DateTime PaymentDate { get; set; }
        [Required]
        [MaxLength(20)]
        public string Method { get; set; } = string.Empty;
    }
}
