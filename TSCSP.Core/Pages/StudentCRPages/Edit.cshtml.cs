using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using TSCSP.Core.Models.Profiles;
using TSCSP.Core.Data;

namespace TSCSP.Core.Pages.StudentCRPages;

public class EditModel : PageModel
{
    private readonly TSCSPCoreContext _context;

    public EditModel(TSCSPCoreContext context)
    {
        _context = context;
    }

    [BindProperty]
    public StudentCR StudentCR { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var studentcr = await _context.Students.FirstOrDefaultAsync(m => m.Id == id);
        if (studentcr is null)
        {
            return NotFound();
        }
        StudentCR = studentcr;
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

        _context.Attach(StudentCR).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!StudentCRExists(StudentCR.Id))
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

    private bool StudentCRExists(int id)
    {
        return _context.Students.Any(e => e.Id == id);
    }
}
