using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using IT_Asset_Management.Models;

namespace IT_Asset_Management.Pages.Assignments
{
    public class ReturnModel : PageModel
    {
        private readonly AssetManagementContext _context;

        public ReturnModel(AssetManagementContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Assignment Assignment { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var assignment = await _context.Assignments
                .Include(a => a.Asset)
                .Include(a => a.Employee)
                .FirstOrDefaultAsync(m => m.AssignmentId == id);

            if (assignment == null)
            {
                return NotFound();
            }

            if (assignment.IsReturned)
            {
                TempData["ErrorMessage"] = "This asset has already been returned.";
                return RedirectToPage("./Index");
            }

            Assignment = assignment;
            Assignment.ReturnDate = DateTime.Today;

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                // Reload the assignment data for display
                Assignment = await _context.Assignments
                    .Include(a => a.Asset)
                    .Include(a => a.Employee)
                    .FirstOrDefaultAsync(m => m.AssignmentId == Assignment.AssignmentId);
                return Page();
            }

            var assignmentToUpdate = await _context.Assignments
                .Include(a => a.Asset)
                .FirstOrDefaultAsync(a => a.AssignmentId == Assignment.AssignmentId);

            if (assignmentToUpdate == null)
            {
                return NotFound();
            }

            if (assignmentToUpdate.IsReturned)
            {
                TempData["ErrorMessage"] = "This asset has already been returned.";
                return RedirectToPage("./Index");
            }

            // Validate return date
            if (Assignment.ReturnDate < assignmentToUpdate.AssignedDate)
            {
                ModelState.AddModelError("Assignment.ReturnDate", "Return date cannot be before the assignment date.");
                Assignment = await _context.Assignments
                    .Include(a => a.Asset)
                    .Include(a => a.Employee)
                    .FirstOrDefaultAsync(m => m.AssignmentId == Assignment.AssignmentId);
                return Page();
            }

            // Update assignment
            assignmentToUpdate.ReturnDate = Assignment.ReturnDate;
            assignmentToUpdate.IsReturned = true;
            assignmentToUpdate.Condition = Assignment.Condition;
            assignmentToUpdate.Notes = Assignment.Notes;

            // Update asset status back to Available
            assignmentToUpdate.Asset.Status = AssetStatus.Available;

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Asset '{assignmentToUpdate.Asset.AssetName}' has been successfully returned.";

            return RedirectToPage("./Index");
        }
    }
}