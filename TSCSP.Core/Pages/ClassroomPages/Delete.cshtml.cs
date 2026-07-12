using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using TSCSP.Core.Models.Classroom;
using TSCSP.Core.Data;

namespace TSCSP.Core.Pages.ClassroomPages;

public class DeleteModel : PageModel
{
    private readonly TSCSPCoreContext _context;

    public DeleteModel(TSCSPCoreContext context)
    {
        _context = context;
    }

    [BindProperty]
    public Classroom Classroom { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var classroom = await _context.Classrooms.FirstOrDefaultAsync(m => m.Id == id);
        if (classroom is null)
        {
            return NotFound();
        }
        else
        {
            Classroom = classroom;
        }

        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var classroom = await _context.Classrooms.FindAsync(id);
        if (classroom != null)
        {
            Classroom = classroom;
            _context.Classrooms.Remove(Classroom);
            await _context.SaveChangesAsync();
        }

        return RedirectToPage("./Index");
    }
}
