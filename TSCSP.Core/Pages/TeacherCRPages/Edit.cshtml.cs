using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using TSCSP.Core.Models.Profiles;
using TSCSP.Core.Data;

namespace TSCSP.Core.Pages.TeacherCRPages;

public class EditModel : PageModel
{
    private readonly TSCSPCoreContext _context;

    public EditModel(TSCSPCoreContext context)
    {
        _context = context;
    }

    [BindProperty]
    public TeacherCR TeacherCR { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var teachercr = await _context.Teachers.FirstOrDefaultAsync(m => m.Id == id);
        if (teachercr is null)
        {
            return NotFound();
        }
        TeacherCR = teachercr;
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

        _context.Attach(TeacherCR).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!TeacherCRExists(TeacherCR.Id))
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

    private bool TeacherCRExists(int id)
    {
        return _context.Teachers.Any(e => e.Id == id);
    }
}
