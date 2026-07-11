using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using TSCSP.Core.Data;
using TSCSP.Core.Models;

namespace TSCSP.Core.Pages.Teachers;

public class IndexModel : PageModel
{
    private readonly TSCSPCoreContext _context;

    public IndexModel(TSCSPCoreContext context)
    {
        _context = context;
    }

    public IList<TeacherCR> Teachers { get; set; } = new List<TeacherCR>();
    public string? SearchString { get; set; }

    public async Task OnGetAsync(string? searchString)
    {
        SearchString = searchString;

        var query = _context.TeachersCR.AsQueryable();

        if (!string.IsNullOrWhiteSpace(searchString))
        {
            query = query.Where(t => t.FullName.Contains(searchString));
        }

        Teachers = await query.OrderBy(t => t.FullName).ToListAsync();
    }
}
