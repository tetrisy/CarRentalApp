using System.ComponentModel.DataAnnotations;

namespace CarRental.Models
{
    public class RentalAddon
    {
        [Key]
        public int RentalAddonId { get; set; }
        public int RentalId { get; set; }
        public Rental? Rental { get; set; }
        public int AddonId { get; set; }
        public Addon? Addon { get; set; }
    }
}
