using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using TSCSP.Core.Models.Classroom;
using TSCSP.Core.Data;

namespace TSCSP.Core.Pages.ClassroomPages;

public class IndexModel : PageModel
{
    private readonly TSCSPCoreContext _context;

    public IndexModel(TSCSPCoreContext context)
    {
        _context = context;
    }

    public IList<Classroom> Classroom { get; set; } = default!;

    public async Task OnGetAsync()
    {
        Classroom = await _context.Classrooms.ToListAsync();
    }
}
