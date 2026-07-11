using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using TSCSP.Core.Data;
using TSCSP.Core.Models.Classroom;

namespace TSCSP.Core.Pages.Teachers;

public class IndexModel(TscspCoreContext context) : PageModel
{
    public IList<TeacherCR> Teachers { get; set; } = [];
    public string? SearchString { get; set; }

    public async Task OnGetAsync(string? searchString)
    {
        SearchString = searchString;

        var query = context.TeachersCR.AsQueryable();

        if (!string.IsNullOrWhiteSpace(searchString))
        {
            query = query.Where(t => t.FullName.Contains(searchString));
        }

        Teachers = await query.OrderBy(t => t.FullName).ToListAsync();
    }
}
