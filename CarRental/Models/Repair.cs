using System.ComponentModel.DataAnnotations;

namespace CarRental.Models
{
    public class Repair
    {
        [Key]
        public int RepairId { get; set; }
        public int CarId { get; set; }
        public Car? Car { get; set; }
        public decimal Price { get; set; }
        public DateTime Date { get; set; }
        public string? Description { get; set; }
    }
}
