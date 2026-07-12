using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using TSCSP.Core.Models.Classroom;
using TSCSP.Core.Data;

namespace TSCSP.Core.Pages.ClassSectionPages;

public class DetailsModel : PageModel
{
    private readonly TSCSPCoreContext _context;
    public DetailsModel(TSCSPCoreContext context)
    {
        _context = context;
    }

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
}
