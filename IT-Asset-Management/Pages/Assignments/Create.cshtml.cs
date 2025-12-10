using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using IT_Asset_Management.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace IT_Asset_Management.Pages.Assignments
{
    public class CreateModel : PageModel
    {
        private readonly AssetManagementContext _context;

        public CreateModel(AssetManagementContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Assignment Assignment { get; set; } = default!;

        public SelectList AvailableAssets { get; set; } = default!;
        public SelectList ActiveEmployees { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? assetId, int? employeeId)
        {
            await LoadSelectLists();

            Assignment = new Assignment
            {
                AssignedDate = DateTime.Today,
                AssignedBy = "IT Administrator", // In a real app, this would come from authentication
                Condition = AssignmentCondition.Excellent
            };

            if (assetId.HasValue)
            {
                Assignment.AssetId = assetId.Value;
            }

            if (employeeId.HasValue)
            {
                Assignment.EmployeeId = employeeId.Value;
            }

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                await LoadSelectLists();
                return Page();
            }

            // Check if asset is available for assignment
            var asset = await _context.Assets.FindAsync(Assignment.AssetId);
            if (asset == null)
            {
                ModelState.AddModelError("Assignment.AssetId", "Selected asset not found.");
                await LoadSelectLists();
                return Page();
            }

            if (asset.Status != AssetStatus.Available)
            {
                ModelState.AddModelError("Assignment.AssetId", "Selected asset is not available for assignment.");
                await LoadSelectLists();
                return Page();
            }

            // Check if employee is active
            var employee = await _context.Employees.FindAsync(Assignment.EmployeeId);
            if (employee == null || !employee.IsActive)
            {
                ModelState.AddModelError("Assignment.EmployeeId", "Selected employee is not active.");
                await LoadSelectLists();
                return Page();
            }

            // Check if employee already has too many assets (business rule: max 10)
            var employeeAssignmentCount = await _context.Assignments
                .CountAsync(a => a.EmployeeId == Assignment.EmployeeId && !a.IsReturned);

            if (employeeAssignmentCount >= 10)
            {
                ModelState.AddModelError("Assignment.EmployeeId", "Employee has reached the maximum limit of 10 assigned assets.");
                await LoadSelectLists();
                return Page();
            }

            // Create the assignment
            _context.Assignments.Add(Assignment);

            // Update asset status to Assigned
            asset.Status = AssetStatus.Assigned;

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Asset '{asset.AssetName}' has been successfully assigned to {employee.FullName}.";

            return RedirectToPage("./Index");
        }

        private async Task LoadSelectLists()
        {
            // Load available assets (not currently assigned)
            var availableAssets = await _context.Assets
                .Where(a => a.Status == AssetStatus.Available)
                .OrderBy(a => a.AssetName)
                .Select(a => new { a.AssetId, DisplayText = $"{a.AssetName} - {a.Brand} {a.Model}" })
                .ToListAsync();

            AvailableAssets = new SelectList(availableAssets, "AssetId", "DisplayText");

            // Load active employees
            var activeEmployees = await _context.Employees
                .Where(e => e.IsActive)
                .OrderBy(e => e.LastName).ThenBy(e => e.FirstName)
                .Select(e => new { e.EmployeeId, DisplayText = $"{e.FullName} - {e.Department}" })
                .ToListAsync();

            ActiveEmployees = new SelectList(activeEmployees, "EmployeeId", "DisplayText");
        }
    }
}