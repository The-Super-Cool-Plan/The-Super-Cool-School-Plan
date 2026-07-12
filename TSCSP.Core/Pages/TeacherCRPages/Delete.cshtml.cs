using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using TSCSP.Core.Models.Profiles;
using TSCSP.Core.Data;

namespace TSCSP.Core.Pages.TeacherCRPages;

public class DeleteModel : PageModel
{
    private readonly TSCSPCoreContext _context;

    public DeleteModel(TSCSPCoreContext context)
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
        else
        {
            TeacherCR = teachercr;
        }

        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var teachercr = await _context.Teachers.FindAsync(id);
        if (teachercr != null)
        {
            TeacherCR = teachercr;
            _context.Teachers.Remove(TeacherCR);
            await _context.SaveChangesAsync();
        }

        return RedirectToPage("./Index");
    }
}
