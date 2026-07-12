using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using TSCSP.Core.Models.Profiles;
using TSCSP.Core.Data;

namespace TSCSP.Core.Pages.TeacherCRPages;

public class DetailsModel : PageModel
{
    private readonly TSCSPCoreContext _context;
    public DetailsModel(TSCSPCoreContext context)
    {
        _context = context;
    }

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
}
