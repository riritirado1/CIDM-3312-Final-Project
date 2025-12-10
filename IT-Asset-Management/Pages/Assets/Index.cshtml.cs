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
    public class IndexModel : PageModel
    {
        private readonly IT_Asset_Management.Models.AssetManagementContext _context;

        public IndexModel(IT_Asset_Management.Models.AssetManagementContext context)
        {
            _context = context;
        }

        public IList<Asset> Asset { get;set; } = default!;

        [BindProperty(SupportsGet = true)]
        public string SearchString { get; set; } = string.Empty;

        [BindProperty(SupportsGet = true)]
        public string SortOrder { get; set; } = string.Empty;

        [BindProperty(SupportsGet = true)]
        public int PageIndex { get; set; } = 1;

        [BindProperty(SupportsGet = true)]
        public string StatusFilter { get; set; } = string.Empty;

        [BindProperty(SupportsGet = true)]
        public string TypeFilter { get; set; } = string.Empty;

        public int TotalPages { get; set; }
        public bool HasPreviousPage => PageIndex > 1;
        public bool HasNextPage => PageIndex < TotalPages;

        public string NameSort { get; set; } = string.Empty;
        public string TypeSort { get; set; } = string.Empty;
        public string StatusSort { get; set; } = string.Empty;
        public string CostSort { get; set; } = string.Empty;

        private const int PageSize = 10;

        public async Task OnGetAsync()
        {
            // Set up sorting parameters
            NameSort = string.IsNullOrEmpty(SortOrder) ? "name_desc" : "";
            TypeSort = SortOrder == "type_asc" ? "type_desc" : "type_asc";
            StatusSort = SortOrder == "status_asc" ? "status_desc" : "status_asc";
            CostSort = SortOrder == "cost_asc" ? "cost_desc" : "cost_asc";

            // Start with all assets and include related data
            var assets = _context.Assets
                .Include(a => a.Assignments.Where(assignment => !assignment.IsReturned))
                .ThenInclude(assignment => assignment.Employee)
                .AsQueryable();

            // Apply search filter
            if (!string.IsNullOrEmpty(SearchString))
            {
                assets = assets.Where(a => a.AssetName.ToLower().Contains(SearchString.ToLower()) ||
                                          a.Brand.ToLower().Contains(SearchString.ToLower()) ||
                                          a.Model.ToLower().Contains(SearchString.ToLower()) ||
                                          a.SerialNumber.ToLower().Contains(SearchString.ToLower()) ||
                                          a.Location.ToLower().Contains(SearchString.ToLower()));
            }

            // Apply status filter
            if (!string.IsNullOrEmpty(StatusFilter) && Enum.TryParse<AssetStatus>(StatusFilter, out var status))
            {
                assets = assets.Where(a => a.Status == status);
            }

            // Apply type filter
            if (!string.IsNullOrEmpty(TypeFilter) && Enum.TryParse<AssetType>(TypeFilter, out var type))
            {
                assets = assets.Where(a => a.AssetType == type);
            }

            // Apply sorting
            assets = SortOrder switch
            {
                "name_desc" => assets.OrderByDescending(a => a.AssetName),
                "type_asc" => assets.OrderBy(a => a.AssetType),
                "type_desc" => assets.OrderByDescending(a => a.AssetType),
                "status_asc" => assets.OrderBy(a => a.Status),
                "status_desc" => assets.OrderByDescending(a => a.Status),
                "cost_asc" => assets.OrderBy(a => a.PurchaseCost),
                "cost_desc" => assets.OrderByDescending(a => a.PurchaseCost),
                _ => assets.OrderBy(a => a.AssetName)
            };

            // Calculate total pages
            var totalAssets = await assets.CountAsync();
            TotalPages = (int)Math.Ceiling(totalAssets / (double)PageSize);

            // Apply paging
            Asset = await assets
                .Skip((PageIndex - 1) * PageSize)
                .Take(PageSize)
                .ToListAsync();
        }
    }
}
