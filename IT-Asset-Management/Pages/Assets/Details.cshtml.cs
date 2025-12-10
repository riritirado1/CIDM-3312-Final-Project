using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using IT_Asset_Management.Models;

namespace IT_Asset_Management.Pages.Assets
{
    public class DetailsModel : PageModel
    {
        private readonly IT_Asset_Management.Models.AssetManagementContext _context;

        public DetailsModel(IT_Asset_Management.Models.AssetManagementContext context)
        {
            _context = context;
        }

        public Asset Asset { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var asset = await _context.Assets
                .Include(a => a.Assignments)
                .ThenInclude(assignment => assignment.Employee)
                .FirstOrDefaultAsync(m => m.AssetId == id);

            if (asset is not null)
            {
                Asset = asset;

                return Page();
            }

            return NotFound();
        }
    }
}
