using System.ComponentModel.DataAnnotations;

namespace CarRental.Models
{
    public class Employee
    {
        [Key]
        public int EmployeeId { get; set; }
        [Required]
        [MaxLength(20)]
        public string FirstName { get; set; } = string.Empty;
        [Required]
        [MaxLength(20)]
        public string LastName { get; set; } = string.Empty;
        public DateTime WhenHired { get; set; }
        public DateTime ContractEnds { get; set; }
        public int BranchId { get; set; }
        public Branch? Branch { get; set; }
        public ICollection<Rental> Rentals { get; set; } = new List<Rental>();
    }
}
