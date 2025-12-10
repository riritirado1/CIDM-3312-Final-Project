using System.ComponentModel.DataAnnotations;

namespace IT_Asset_Management.Models
{
    public class Assignment
    {
        public int AssignmentId { get; set; }
        
        [Required]
        [Display(Name = "Asset")]
        public int AssetId { get; set; }
        
        [Required]
        [Display(Name = "Employee")]
        public int EmployeeId { get; set; }
        
        [Display(Name = "Assigned Date")]
        [DataType(DataType.Date)]
        public DateTime AssignedDate { get; set; } = DateTime.Today;
        
        [Display(Name = "Return Date")]
        [DataType(DataType.Date)]
        public DateTime? ReturnDate { get; set; }
        
        [Display(Name = "Returned")]
        public bool IsReturned { get; set; } = false;
        
        public AssignmentCondition Condition { get; set; } = AssignmentCondition.Excellent;
        
        public string Notes { get; set; } = string.Empty;
        
        [Required]
        [Display(Name = "Assigned By")]
        public string AssignedBy { get; set; } = string.Empty;
        
        // Navigation properties
        public Asset Asset { get; set; } = null!;
        public Employee Employee { get; set; } = null!;
    }
    
    public enum AssignmentCondition
    {
        Excellent, Good, Fair, Poor
    }
}