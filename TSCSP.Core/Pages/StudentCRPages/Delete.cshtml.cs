using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using TSCSP.Core.Models.Profiles;
using TSCSP.Core.Data;

namespace TSCSP.Core.Pages.StudentCRPages;

public class DeleteModel : PageModel
{
    private readonly TSCSPCoreContext _context;

    public DeleteModel(TSCSPCoreContext context)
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
        else
        {
            StudentCR = studentcr;
        }

        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var studentcr = await _context.Students.FindAsync(id);
        if (studentcr != null)
        {
            StudentCR = studentcr;
            _context.Students.Remove(StudentCR);
            await _context.SaveChangesAsync();
        }

        return RedirectToPage("./Index");
    }
}
