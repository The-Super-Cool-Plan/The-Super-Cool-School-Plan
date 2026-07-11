using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using TSCSP.Core.Data;
using TSCSP.Core.Models.Classroom;

namespace TSCSP.Core.Pages.Students;

public class IndexModel(TscspCoreContext context) : PageModel
{
    public string? SearchString { get; set; }
    public IList<StudentCR> Students { get; set; } = [];

    public async Task OnGetAsync(string? searchString)
    {
        SearchString = searchString;

        var query = context.StudentsCR.AsQueryable();

        if (!string.IsNullOrWhiteSpace(searchString))
        {
            query = query.Where(s => s.FullName.Contains(searchString) || s.SchoolId.Contains(searchString));
        }

        Students = await query.OrderBy(s => s.FullName).Take(50).ToListAsync();
    }
}
