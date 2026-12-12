using System.ComponentModel.DataAnnotations;

namespace CarRental.Models
{
    public class Insurance
    {
        [Key]
        public int InsuranceId { get; set; }
        public int CarId { get; set; }
        public Car? Car { get; set; }
        public decimal Price { get; set; }
        public DateTime WhenEnds { get; set; }
    }
}
