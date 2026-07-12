using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using TSCSP.Core.Models.Profiles;
using TSCSP.Core.Data;

namespace TSCSP.Core.Pages.TeacherCRPages;

public class IndexModel : PageModel
{
    private readonly TSCSPCoreContext _context;

    public IndexModel(TSCSPCoreContext context)
    {
        _context = context;
    }

    public IList<TeacherCR> TeacherCR { get; set; } = default!;

    public async Task OnGetAsync()
    {
        TeacherCR = await _context.Teachers.ToListAsync();
    }
}
