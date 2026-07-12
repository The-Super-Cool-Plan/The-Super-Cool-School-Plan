using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using TSCSP.Core.Models.Classroom;
using TSCSP.Core.Data;

namespace TSCSP.Core.Pages.ClassSectionPages;

public class DeleteModel : PageModel
{
    private readonly TSCSPCoreContext _context;

    public DeleteModel(TSCSPCoreContext context)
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
        else
        {
            ClassSection = classsection;
        }

        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int? classsectionid)
    {
        if (classsectionid is null)
        {
            return NotFound();
        }

        var classsection = await _context.ClassSections.FindAsync(classsectionid);
        if (classsection != null)
        {
            ClassSection = classsection;
            _context.ClassSections.Remove(ClassSection);
            await _context.SaveChangesAsync();
        }

        return RedirectToPage("./Index");
    }
}
