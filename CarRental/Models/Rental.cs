using System.ComponentModel.DataAnnotations;

namespace CarRental.Models
{
    public class Rental
    {
        [Key]
        public int RentalId { get; set; }
        public int ClientId { get; set; }
        public Client? Client { get; set; }
        public int CarId { get; set; }
        public Car? Car { get; set; }
        public int EmployeeId { get; set; }
        public Employee? Employee { get; set; }
        public DateTime RentalStart { get; set; }
        public DateTime RentalEnd { get; set; }
        public decimal TotalPrice { get; set; }
        [Required]
        [MaxLength(20)]
        public string Status { get; set; } = string.Empty;
        public ICollection<Payment> Payments { get; set; } = new List<Payment>();
        public ICollection<RentalAddon> RentalAddons { get; set; } = new List<RentalAddon>();
    }
}
