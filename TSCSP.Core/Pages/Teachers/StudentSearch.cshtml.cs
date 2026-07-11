using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using MiguelStandaloneClassroom.Data;
using MiguelStandaloneClassroom.Models;

namespace MiguelStandaloneClassroom.Pages.Teachers;

public class StudentSearchModel : PageModel
{
    private readonly SchoolContext _context;

    public StudentSearchModel(SchoolContext context)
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
