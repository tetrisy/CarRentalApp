using System.ComponentModel.DataAnnotations;

namespace CarRental.Models
{
    public class Addon
    {
        [Key]
        public int AddonId { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;
        [Required]
        public decimal PricePerDay { get; set; }
        [MaxLength(200)]
        public string? Description { get; set; }
        public ICollection<RentalAddon> RentalAddons { get; set; } = new List<RentalAddon>();
    }
}
