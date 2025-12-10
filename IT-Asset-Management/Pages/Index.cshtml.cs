using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using IT_Asset_Management.Models;

namespace IT_Asset_Management.Pages;

public class IndexModel : PageModel
{
    private readonly AssetManagementContext _context;

    public IndexModel(AssetManagementContext context)
    {
        _context = context;
    }

    public int TotalAssets { get; set; }
    public int AvailableAssets { get; set; }
    public int AssignedAssets { get; set; }
    public int TotalEmployees { get; set; }
    public List<Assignment> RecentAssignments { get; set; } = new();
    public List<Asset> ExpiringWarranties { get; set; } = new();

    public async Task OnGetAsync()
    {
        TotalAssets = await _context.Assets.CountAsync();
        AvailableAssets = await _context.Assets.CountAsync(a => a.Status == AssetStatus.Available);
        AssignedAssets = await _context.Assets.CountAsync(a => a.Status == AssetStatus.Assigned);
        TotalEmployees = await _context.Employees.CountAsync(e => e.IsActive);
        
        RecentAssignments = await _context.Assignments
            .Include(a => a.Asset)
            .Include(a => a.Employee)
            .Where(a => !a.IsReturned)
            .OrderByDescending(a => a.AssignedDate)
            .Take(5)
            .ToListAsync();
            
        ExpiringWarranties = await _context.Assets
            .Where(a => a.WarrantyExpiration <= DateTime.Today.AddDays(90) && 
                       a.WarrantyExpiration > DateTime.Today)
            .OrderBy(a => a.WarrantyExpiration)
            .Take(5)
            .ToListAsync();
    }
}
