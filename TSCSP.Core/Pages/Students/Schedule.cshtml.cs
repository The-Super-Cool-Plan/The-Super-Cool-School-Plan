using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using MiguelStandaloneClassroom.Data;
using MiguelStandaloneClassroom.Models;

namespace MiguelStandaloneClassroom.Pages.Students;

public class ScheduleModel : PageModel
{
    private readonly SchoolContext _context;

    public ScheduleModel(SchoolContext context)
    {
        _context = context;
    }

    public StudentCR? Student { get; set; }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        Student = await _context.Students
            .Include(s => s.Enrollments)
                .ThenInclude(e => e.ClassSection)
                    .ThenInclude(c => c.Course)
            .Include(s => s.Enrollments)
                .ThenInclude(e => e.ClassSection)
                    .ThenInclude(c => c.Teacher)
            .Include(s => s.Enrollments)
                .ThenInclude(e => e.ClassSection)
                    .ThenInclude(c => c.Classroom)
            .FirstOrDefaultAsync(s => s.Id == id);

        if (Student == null)
        {
            return NotFound();
        }

        return Page();
    }
}
