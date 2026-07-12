using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using TSCSP.Core.Data;
using TSCSP.Core.Models.Profiles;

namespace TSCSP.Core.Pages.Students;

public class ScheduleModel : PageModel
{
    private readonly TSCSPCoreContext _context;

    public ScheduleModel(TSCSPCoreContext context)
    {
        _context = context;
    }

    public StudentCR? Student { get; set; }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        Student = await _context.Students
            //.Include(s => s.Enrollments)
            //    .ThenInclude(e => e.ClassSection)
            //        .ThenInclude(c => c.Course)
            //.Include(s => s.Enrollments)
            //    .ThenInclude(e => e.ClassSection)
            //        .ThenInclude(c => c.Teacher)
            //.Include(s => s.Enrollments)
            //    .ThenInclude(e => e.ClassSection)
            //        .ThenInclude(c => c.Classroom)
            .FirstOrDefaultAsync(s => s.Id == id);

        if (Student == null)
        {
            return NotFound();
        }

        return Page();
    }
}
