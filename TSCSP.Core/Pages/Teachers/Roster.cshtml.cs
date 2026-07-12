using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using TSCSP.Core.Data;
using TSCSP.Core.Models.Profiles;

namespace TSCSP.Core.Pages.Teachers;

public class RosterModel : PageModel
{
    private readonly TSCSPCoreContext _context;

    public RosterModel(TSCSPCoreContext context)
    {
        _context = context;
    }

    public TeacherCR? Teacher { get; set; }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        Teacher = await _context.Teachers
            //.Include(t => t.ClassSections)
            //    .ThenInclude(s => s.Course)
            //.Include(t => t.ClassSections)
            //    .ThenInclude(s => s.Classroom)
            //.Include(t => t.ClassSections)
            //    .ThenInclude(s => s.Enrollments)
            //        .ThenInclude(e => e.Student)
            .FirstOrDefaultAsync(t => t.Id == id);

        if (Teacher == null)
        {
            return NotFound();
        }

        return Page();
    }
}
