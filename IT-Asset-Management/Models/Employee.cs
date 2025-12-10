using System.ComponentModel.DataAnnotations;

namespace IT_Asset_Management.Models
{
    public class Employee
    {
        public int EmployeeId { get; set; }
        
        [Required]
        [Display(Name = "First Name")]
        public string FirstName { get; set; } = string.Empty;
        
        [Required]
        [Display(Name = "Last Name")]
        public string LastName { get; set; } = string.Empty;
        
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;
        
        [Display(Name = "Employee Number")]
        public string EmployeeNumber { get; set; } = string.Empty;
        
        [Required]
        public string Department { get; set; } = string.Empty;
        
        [Display(Name = "Job Title")]
        public string JobTitle { get; set; } = string.Empty;
        
        [Display(Name = "Phone Number")]
        [Phone]
        public string PhoneNumber { get; set; } = string.Empty;
        
        [Display(Name = "Hire Date")]
        [DataType(DataType.Date)]
        public DateTime HireDate { get; set; }
        
        [Display(Name = "Active")]
        public bool IsActive { get; set; } = true;
        
        [Display(Name = "Manager")]
        public int? ManagerId { get; set; }
        
        [Display(Name = "Full Name")]
        public string FullName => $"{FirstName} {LastName}";
        
        // Navigation properties
        public Employee? Manager { get; set; }
        public List<Employee> Subordinates { get; set; } = new();
        public List<Assignment> Assignments { get; set; } = new();
    }
}