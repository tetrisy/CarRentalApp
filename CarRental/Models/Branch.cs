using System.ComponentModel.DataAnnotations;

namespace CarRental.Models
{
    public class Branch
    {
        [Key]
        public int BranchId { get; set; }

        [Required]
        [MaxLength(100)]
        public string Localization { get; set; } = string.Empty;

        public ICollection<Car> Cars { get; set; } = new List<Car>();
        public ICollection<Employee> Employees { get; set; } = new List<Employee>();
    }
}
