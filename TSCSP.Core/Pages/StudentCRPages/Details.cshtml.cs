using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using TSCSP.Core.Models.Profiles;
using TSCSP.Core.Data;

namespace TSCSP.Core.Pages.StudentCRPages;

public class DetailsModel : PageModel
{
    private readonly TSCSPCoreContext _context;
    public DetailsModel(TSCSPCoreContext context)
    {
        _context = context;
    }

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
}
