using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using MiguelStandaloneClassroom.Data;
using MiguelStandaloneClassroom.Models;

namespace MiguelStandaloneClassroom.Pages.Teachers;

public class IndexModel : PageModel
{
    private readonly SchoolContext _context;

    public IndexModel(SchoolContext context)
    {
        _context = context;
    }

    public IList<TeacherCR> Teachers { get; set; } = new List<TeacherCR>();
    public string? SearchString { get; set; }

    public async Task OnGetAsync(string? searchString)
    {
        SearchString = searchString;

        var query = _context.Teachers.AsQueryable();

        if (!string.IsNullOrWhiteSpace(searchString))
        {
            query = query.Where(t => t.FullName.Contains(searchString));
        }

        Teachers = await query.OrderBy(t => t.FullName).ToListAsync();
    }
}
