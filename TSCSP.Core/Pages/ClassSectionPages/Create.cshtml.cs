using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TSCSP.Core.Data;
using TSCSP.Core.Models.Classroom;

namespace TSCSP.Core.Pages.ClassSectionPages;

public class CreateModel : PageModel
{
    private readonly TSCSPCoreContext _context;

    public CreateModel(TSCSPCoreContext context)
    {
        _context = context;
    }

    public IActionResult OnGet()
    {
        ViewData["CourseId"] = new SelectList(_context.Courses, "CourseId", "CourseName");
        ViewData["TeacherId"] = new SelectList(_context.Teachers, "Id", "FullName");
        ViewData["ClassroomId"] = new SelectList(_context.Classrooms, "Id", "RoomLabel");

        return Page();
    }

    [BindProperty]
    public ClassSection ClassSection { get; set; } = default!;

    // To protect from overposting attacks, see https://aka.ms/RazorPagesCRUD.
    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        _context.ClassSections.Add(ClassSection);
        await _context.SaveChangesAsync();

        return RedirectToPage("./Index");
    }
}
