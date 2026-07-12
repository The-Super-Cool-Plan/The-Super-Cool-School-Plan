using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using TSCSP.Core.Models.Classroom;
using TSCSP.Core.Data;

namespace TSCSP.Core.Pages.ClassroomPages;

public class DetailsModel : PageModel
{
    private readonly TSCSPCoreContext _context;
    public DetailsModel(TSCSPCoreContext context)
    {
        _context = context;
    }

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
}
