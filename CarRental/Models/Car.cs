using System.ComponentModel.DataAnnotations;

namespace CarRental.Models
{
    public class Car
    {
        [Key]
        public int CarId { get; set; }

        [Required]
        [MaxLength(20)]
        public string Brand { get; set; } = string.Empty;
        [Required]
        [MaxLength(20)]
        public string Model { get; set; } = string.Empty;
        public int Year { get; set; }
        [Required]
        [MaxLength(20)]
        public string Category { get; set; } = string.Empty;
        [Required]
        [MaxLength(20)]
        public string LicensePlate { get; set; } = string.Empty;
        public decimal DailyRate { get; set; }
        public int BranchId { get; set; }
        public Branch? Branch { get; set; }
        public DateTime WhenBought { get; set; }
        public ICollection<Rental> Rentals { get; set; } = new List<Rental>();
        public ICollection<Insurance> Insurances { get; set; } = new List<Insurance>();
        public ICollection<Repair> Repairs { get; set; } = new List<Repair>();
    }
}
