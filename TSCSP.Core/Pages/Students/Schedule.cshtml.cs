using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using TSCSP.Core.Data;
using TSCSP.Core.Models.Classroom;

namespace TSCSP.Core.Pages.Students;

public class ScheduleModel(TscspCoreContext context) : PageModel
{
    public StudentCR? Student { get; set; }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        Student = await context.StudentsCR
            .Include(s => s.Enrollments)
                .ThenInclude(e => e.ClassSection)
                    .ThenInclude(c => c!.Course)
            .Include(s => s.Enrollments)
                .ThenInclude(e => e.ClassSection)
                    .ThenInclude(c => c!.Teacher)
            .Include(s => s.Enrollments)
                .ThenInclude(e => e.ClassSection)
                    .ThenInclude(c => c!.Classroom)
            .FirstOrDefaultAsync(s => s.Id == id);

        if (Student == null)
        {
            return NotFound();
        }

        return Page();
    }
}
