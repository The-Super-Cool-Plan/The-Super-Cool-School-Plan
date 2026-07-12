using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using TSCSP.Core.Models.Classroom;
using TSCSP.Core.Data;

namespace TSCSP.Core.Pages.CoursePages;

public class IndexModel : PageModel
{
    private readonly TSCSPCoreContext _context;

    public IndexModel(TSCSPCoreContext context)
    {
        _context = context;
    }

    public IList<Course> Course { get; set; } = default!;

    public async Task OnGetAsync()
    {
        Course = await _context.Courses.ToListAsync();
    }
}
