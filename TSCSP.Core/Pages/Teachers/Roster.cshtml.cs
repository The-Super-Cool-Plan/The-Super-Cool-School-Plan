using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using MiguelStandaloneClassroom.Data;
using MiguelStandaloneClassroom.Models;

namespace MiguelStandaloneClassroom.Pages.Teachers;

public class RosterModel : PageModel
{
    private readonly SchoolContext _context;

    public RosterModel(SchoolContext context)
    {
        _context = context;
    }

    public TeacherCR? Teacher { get; set; }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        Teacher = await _context.Teachers
            .Include(t => t.ClassSections)
                .ThenInclude(s => s.Course)
            .Include(t => t.ClassSections)
                .ThenInclude(s => s.Classroom)
            .Include(t => t.ClassSections)
                .ThenInclude(s => s.Enrollments)
                    .ThenInclude(e => e.Student)
            .FirstOrDefaultAsync(t => t.Id == id);

        if (Teacher == null)
        {
            return NotFound();
        }

        return Page();
    }
}
