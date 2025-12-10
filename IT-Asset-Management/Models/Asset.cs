using System.ComponentModel.DataAnnotations;

namespace IT_Asset_Management.Models
{
    public class Asset
    {
        public int AssetId { get; set; }
        
        [Required]
        [Display(Name = "Asset Name")]
        public string AssetName { get; set; } = string.Empty;
        
        [Required]
        [Display(Name = "Asset Type")]
        public AssetType AssetType { get; set; }
        
        public string Brand { get; set; } = string.Empty;
        
        public string Model { get; set; } = string.Empty;
        
        [Display(Name = "Serial Number")]
        public string SerialNumber { get; set; } = string.Empty;
        
        [Display(Name = "Purchase Date")]
        [DataType(DataType.Date)]
        public DateTime PurchaseDate { get; set; }
        
        [Display(Name = "Purchase Cost")]
        [DataType(DataType.Currency)]
        public decimal PurchaseCost { get; set; }
        
        [Display(Name = "Warranty Expiration")]
        [DataType(DataType.Date)]
        public DateTime WarrantyExpiration { get; set; }
        
        [Required]
        public AssetStatus Status { get; set; } = AssetStatus.Available;
        
        public string Location { get; set; } = string.Empty;
        
        public string Description { get; set; } = string.Empty;
        
        // Navigation properties
        public List<Assignment> Assignments { get; set; } = new();
    }
    
    public enum AssetType
    {
        Laptop, Desktop, Monitor, Printer, Router, Software
    }
    
    public enum AssetStatus
    {
        Available, Assigned, Maintenance, Retired
    }
}