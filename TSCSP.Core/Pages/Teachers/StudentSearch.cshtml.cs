using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using TSCSP.Core.Data;
using TSCSP.Core.Models.Classroom;

namespace TSCSP.Core.Pages.Teachers;

public class StudentSearchModel(TscspCoreContext context) : PageModel
{
    public int TeacherId { get; set; }
    public string? SearchString { get; set; }
    public IList<StudentCR> Students { get; set; } = [];

    public async Task OnGetAsync(int teacherId, string? searchString)
    {
        TeacherId = teacherId;
        SearchString = searchString;

        if (string.IsNullOrWhiteSpace(searchString))
        {
            return;
        }

        Students = await context.StudentsCR
            .Where(s => s.FullName.Contains(searchString) || s.SchoolId.Contains(searchString))
            .OrderBy(s => s.FullName)
            .ToListAsync();
    }
}
