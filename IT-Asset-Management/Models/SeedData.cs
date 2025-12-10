using Microsoft.EntityFrameworkCore;

namespace IT_Asset_Management.Models
{
    public static class SeedData
    {
        public static void Initialize(ModelBuilder modelBuilder)
        {
            // Seed Employees (30 records for paging)
            var employees = new List<Employee>();
            string[] firstNames = { "John", "Jane", "Michael", "Sarah", "David", "Lisa", "Robert", "Emily", "William", "Amanda", 
                                   "James", "Jessica", "Christopher", "Ashley", "Daniel", "Jennifer", "Matthew", "Michelle", "Anthony", "Stephanie",
                                   "Mark", "Nicole", "Donald", "Elizabeth", "Steven", "Kimberly", "Paul", "Dorothy", "Andrew", "Carol" };
            string[] lastNames = { "Smith", "Johnson", "Williams", "Brown", "Jones", "Garcia", "Miller", "Davis", "Rodriguez", "Martinez",
                                  "Hernandez", "Lopez", "Gonzalez", "Wilson", "Anderson", "Thomas", "Taylor", "Moore", "Jackson", "Martin",
                                  "Lee", "Perez", "Thompson", "White", "Harris", "Sanchez", "Clark", "Ramirez", "Lewis", "Robinson" };
            
            for (int i = 1; i <= 30; i++)
            {
                employees.Add(new Employee
                {
                    EmployeeId = i,
                    FirstName = firstNames[i - 1],
                    LastName = lastNames[i - 1],
                    Email = $"{firstNames[i - 1].ToLower()}.{lastNames[i - 1].ToLower()}@company.com",
                    EmployeeNumber = $"EMP{i:D4}",
                    Department = GetDepartment(i),
                    JobTitle = GetJobTitle(i),
                    PhoneNumber = $"555-{1000 + i}",
                    HireDate = DateTime.Today.AddDays(-365 + (i * 12)),
                    IsActive = true,
                    ManagerId = i > 5 ? ((i - 1) / 5) + 1 : null
                });
            }
            modelBuilder.Entity<Employee>().HasData(employees);
            
            // Seed Assets (35 records for paging)
            var assets = new List<Asset>();
            string[] assetNames = { "Dell Laptop XPS 13", "HP Desktop Pro", "Samsung Monitor 27\"", "Canon Printer MF644", "Cisco Router RV340",
                                   "Microsoft Office 365", "MacBook Pro M2", "Dell Monitor U2720Q", "HP Laptop EliteBook", "Brother Printer HL-L2350",
                                   "Netgear Router R6700", "Adobe Creative Suite", "Surface Laptop Studio", "LG Monitor 32UN880", "Dell Desktop OptiPlex",
                                   "Epson Printer WF-3720", "ASUS Router AX6000", "AutoCAD License", "ThinkPad X1 Carbon", "ViewSonic Monitor VP2468",
                                   "HP Desktop EliteDesk", "Canon Printer PIXMA", "TP-Link Router Archer", "Slack Enterprise", "iPad Pro 12.9",
                                   "Dell Monitor S2722DC", "Lenovo Desktop ThinkCentre", "Xerox Printer VersaLink", "Linksys Router EA8300", "Zoom Pro License",
                                   "Surface Pro 9", "ASUS Monitor PA278QV", "HP Desktop Pavilion", "Brother Printer MFC-L2750", "D-Link Router DIR-867" };
            
            for (int i = 1; i <= 35; i++)
            {
                assets.Add(new Asset
                {
                    AssetId = i,
                    AssetName = assetNames[i - 1],
                    AssetType = GetAssetType(i),
                    Brand = GetBrand(i),
                    Model = $"Model{i:D3}",
                    SerialNumber = $"SN{i:D6}",
                    PurchaseDate = DateTime.Today.AddDays(-730 + (i * 20)),
                    PurchaseCost = GetAssetCost(i),
                    WarrantyExpiration = DateTime.Today.AddDays(365 + (i * 30)),
                    Status = GetAssetStatus(i),
                    Location = GetLocation(i),
                    Description = GetAssetDescription(i)
                });
            }
            modelBuilder.Entity<Asset>().HasData(assets);
            
            // Seed Assignments
            var assignments = new List<Assignment>();
            for (int i = 1; i <= 25; i++)
            {
                assignments.Add(new Assignment
                {
                    AssignmentId = i,
                    AssetId = i,
                    EmployeeId = (i % 30) + 1,
                    AssignedDate = DateTime.Today.AddDays(-30 + i),
                    ReturnDate = i % 5 == 0 ? DateTime.Today.AddDays(-5) : null,
                    IsReturned = i % 5 == 0,
                    Condition = (AssignmentCondition)(i % 4),
                    Notes = GetAssignmentNotes(i),
                    AssignedBy = "IT Administrator"
                });
            }
            modelBuilder.Entity<Assignment>().HasData(assignments);
        }
        
        private static string GetDepartment(int index)
        {
            string[] departments = { "Information Technology", "Human Resources", "Finance", "Marketing", "Sales", "Operations", "Legal", "Accounting" };
            return departments[(index - 1) % departments.Length];
        }
        
        private static string GetJobTitle(int index)
        {
            string[] titles = { "Manager", "Senior Analyst", "Coordinator", "Specialist", "Associate", "Director", "Vice President", "Analyst" };
            return titles[(index - 1) % titles.Length];
        }
        
        private static string GetBrand(int index)
        {
            string[] brands = { "Dell", "HP", "Lenovo", "Apple", "Microsoft", "ASUS", "Samsung", "LG", "Canon", "Brother" };
            return brands[(index - 1) % brands.Length];
        }
        
        private static string GetLocation(int index)
        {
            string[] locations = { "Building A - Floor 1", "Building A - Floor 2", "Building B - Floor 1", 
                                  "Building B - Floor 2", "Building C - Floor 1", "Conference Room A", "Conference Room B", "Remote Office" };
            return locations[(index - 1) % locations.Length];
        }
        
        private static AssetType GetAssetType(int index)
        {
            if (index <= 10) return AssetType.Laptop;
            if (index <= 15) return AssetType.Desktop;
            if (index <= 20) return AssetType.Monitor;
            if (index <= 25) return AssetType.Printer;
            if (index <= 30) return AssetType.Router;
            return AssetType.Software;
        }
        
        private static decimal GetAssetCost(int index)
        {
            var assetType = GetAssetType(index);
            return assetType switch
            {
                AssetType.Laptop => 800 + (index * 50),
                AssetType.Desktop => 600 + (index * 40),
                AssetType.Monitor => 200 + (index * 20),
                AssetType.Printer => 150 + (index * 15),
                AssetType.Router => 100 + (index * 10),
                AssetType.Software => 50 + (index * 5),
                _ => 500
            };
        }
        
        private static AssetStatus GetAssetStatus(int index)
        {
            if (index <= 20) return AssetStatus.Assigned;
            if (index <= 30) return AssetStatus.Available;
            if (index <= 33) return AssetStatus.Maintenance;
            return AssetStatus.Retired;
        }
        
        private static string GetAssetDescription(int index)
        {
            var assetType = GetAssetType(index);
            return assetType switch
            {
                AssetType.Laptop => $"High-performance laptop for business use with {8 + (index % 3) * 8}GB RAM and SSD storage.",
                AssetType.Desktop => $"Business desktop computer with Intel Core processor and {8 + (index % 4) * 4}GB RAM.",
                AssetType.Monitor => $"{20 + (index % 3) * 4}\" professional monitor with Full HD resolution and adjustable stand.",
                AssetType.Printer => "Multi-function printer with scanning, copying, and wireless connectivity capabilities.",
                AssetType.Router => "Enterprise-grade wireless router with advanced security features and high-speed connectivity.",
                AssetType.Software => "Professional software license for business productivity and collaboration tools.",
                _ => "Standard IT equipment for business operations."
            };
        }
        
        private static string GetAssignmentNotes(int index)
        {
            string[] notes = { 
                "Standard laptop assignment for daily work tasks",
                "Desktop computer for graphic design work",
                "Monitor assigned for dual-screen setup",
                "Printer for departmental use",
                "Router for conference room network",
                "Software license for project management",
                "Replacement laptop due to hardware failure",
                "Temporary assignment pending permanent setup",
                "Assigned for remote work requirements",
                "Equipment for new hire onboarding"
            };
            return notes[(index - 1) % notes.Length];
        }
    }
}