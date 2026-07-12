using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using TSCSP.Core.Data;
using TSCSP.Core.Models.Profiles;

namespace TSCSP.Core.Pages.Teachers;

public class StudentSearchModel : PageModel
{
    private readonly TSCSPCoreContext _context;

    public StudentSearchModel(TSCSPCoreContext context)
    {
        _context = context;
    }

    public int TeacherId { get; set; }
    public string? SearchString { get; set; }
    public IList<StudentCR> Students { get; set; } = new List<StudentCR>();

    public async Task OnGetAsync(int teacherId, string? searchString)
    {
        TeacherId = teacherId;
        SearchString = searchString;

        if (string.IsNullOrWhiteSpace(searchString))
        {
            return;
        }

        Students = await _context.Students
            .Where(s => s.FullName.Contains(searchString) || s.SchoolId.Contains(searchString))
            .OrderBy(s => s.FullName)
            .ToListAsync();
    }
}
