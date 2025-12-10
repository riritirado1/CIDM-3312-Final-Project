using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using IT_Asset_Management.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace IT_Asset_Management.Pages.Assignments
{
    public class IndexModel : PageModel
    {
        private readonly AssetManagementContext _context;

        public IndexModel(AssetManagementContext context)
        {
            _context = context;
        }

        public IList<Assignment> Assignment { get; set; } = default!;

        [BindProperty(SupportsGet = true)]
        public string SearchString { get; set; } = string.Empty;

        [BindProperty(SupportsGet = true)]
        public string StatusFilter { get; set; } = string.Empty;

        public async Task OnGetAsync()
        {
            var assignments = _context.Assignments
                .Include(a => a.Asset)
                .Include(a => a.Employee)
                .AsQueryable();

            if (!string.IsNullOrEmpty(SearchString))
            {
                assignments = assignments.Where(a => 
                    a.Asset.AssetName.ToLower().Contains(SearchString.ToLower()) ||
                    a.Employee.FirstName.ToLower().Contains(SearchString.ToLower()) ||
                    a.Employee.LastName.ToLower().Contains(SearchString.ToLower()) ||
                    a.AssignedBy.ToLower().Contains(SearchString.ToLower()));
            }

            if (!string.IsNullOrEmpty(StatusFilter))
            {
                bool isReturned = StatusFilter == "returned";
                assignments = assignments.Where(a => a.IsReturned == isReturned);
            }

            Assignment = await assignments
                .OrderByDescending(a => a.AssignedDate)
                .ToListAsync();
        }
    }
}