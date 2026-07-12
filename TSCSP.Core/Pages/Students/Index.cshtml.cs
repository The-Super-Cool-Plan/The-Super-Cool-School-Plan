using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using TSCSP.Core.Data;
using TSCSP.Core.Models.Profiles;

namespace TSCSP.Core.Pages.Students;

public class IndexModel : PageModel
{
    private readonly TSCSPCoreContext _context;

    public IndexModel(TSCSPCoreContext context)
    {
        _context = context;
    }

    public string? SearchString { get; set; }
    public IList<StudentCR> Students { get; set; } = new List<StudentCR>();

    public async Task OnGetAsync(string? searchString)
    {
        SearchString = searchString;

        var query = _context.Students.AsQueryable();

        if (!string.IsNullOrWhiteSpace(searchString))
        {
            query = query.Where(s => s.FullName.Contains(searchString) || s.SchoolId.Contains(searchString));
        }

        Students = await query.OrderBy(s => s.FullName).Take(50).ToListAsync();
    }
}
