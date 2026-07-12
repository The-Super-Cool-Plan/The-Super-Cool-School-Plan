using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TSCSP.Core.Data;
using TSCSP.Core.Models.Classroom;

namespace TSCSP.Core.Pages.ClassSectionPages;

public class EditModel : PageModel
{
    private readonly TSCSPCoreContext _context;

    public EditModel(TSCSPCoreContext context)
    {
        _context = context;
    }

    [BindProperty]
    public ClassSection ClassSection { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int? classsectionid)
    {
        if (classsectionid is null)
        {
            return NotFound();
        }

        var classsection = await _context.ClassSections.FirstOrDefaultAsync(m => m.ClassSectionId == classsectionid);
        if (classsection is null)
        {
            return NotFound();
        }

        ViewData["CourseId"] = new SelectList(_context.Courses, "CourseId", "CourseName", classsection.CourseId);
        ViewData["TeacherId"] = new SelectList(_context.Teachers, "Id", "FullName", classsection.TeacherId);
        ViewData["ClassroomId"] = new SelectList(_context.Classrooms, "Id", "RoomLabel", classsection.ClassroomId);

        ClassSection = classsection;
        return Page();
    }

    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see https://aka.ms/RazorPagesCRUD.
    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        _context.Attach(ClassSection).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!ClassSectionExists(ClassSection.ClassSectionId))
            {
                return NotFound();
            }
            else
            {
                throw;
            }
        }

        return RedirectToPage("./Index");
    }

    private bool ClassSectionExists(int classsectionid)
    {
        return _context.ClassSections.Any(e => e.ClassSectionId == classsectionid);
    }
}
