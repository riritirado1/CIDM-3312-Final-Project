using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using IT_Asset_Management.Models;

namespace IT_Asset_Management.Pages.Employees
{
    public class IndexModel : PageModel
    {
        private readonly IT_Asset_Management.Models.AssetManagementContext _context;

        public IndexModel(IT_Asset_Management.Models.AssetManagementContext context)
        {
            _context = context;
        }

        public IList<Employee> Employee { get;set; } = default!;

        public async Task OnGetAsync()
        {
            Employee = await _context.Employees
                .Include(e => e.Manager).ToListAsync();
        }
    }
}
