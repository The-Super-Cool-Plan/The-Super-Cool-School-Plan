using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using TSCSP.Core.Models.Classroom;
using TSCSP.Core.Data;

namespace TSCSP.Core.Pages.ClassroomPages;

public class EditModel : PageModel
{
    private readonly TSCSPCoreContext _context;

    public EditModel(TSCSPCoreContext context)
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
        Classroom = classroom;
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

        _context.Attach(Classroom).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!ClassroomExists(Classroom.Id))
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

    private bool ClassroomExists(int id)
    {
        return _context.Classrooms.Any(e => e.Id == id);
    }
}
