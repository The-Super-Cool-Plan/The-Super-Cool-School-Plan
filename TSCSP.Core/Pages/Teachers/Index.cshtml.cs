using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Polly;
using TSCSP.Core.Data;
using TSCSP.Core.Models.Profiles;

namespace TSCSP.Core.Pages.Teachers;

public class IndexModel : PageModel
{
    private readonly TSCSPCoreContext _context;

    public IndexModel(TSCSPCoreContext context)
    {
        _context = context;
    }

    public IList<TeacherCR> Teachers { get; set; } = new List<TeacherCR>();
    public string? SearchString { get; set; }

    public async Task OnGetAsync(string? searchString)
    {
        SearchString = searchString;

        var query = _context.Teachers.AsQueryable();

        if (!string.IsNullOrWhiteSpace(searchString))
        {
            query = query.Where(t => t.FullName.Contains(searchString));
        }
        if (Teachers.Count != 0)
        {
            Teachers = await query.OrderBy(t => t.FullName).ToListAsync();
        }
        else
        {
            var teachers = new TeacherCR[]
            {
                new TeacherCR { FullName = "Mr. Vargas", SubjectArea = "Mathematics", PlanningPeriod = 3 },
                new TeacherCR { FullName = "Ms. Govea", SubjectArea = "English", PlanningPeriod = 4 },
                new TeacherCR { FullName = "Mr. Rodriguez", SubjectArea = "Science", PlanningPeriod = 5 },
                new TeacherCR { FullName = "Mrs. Hernandez", SubjectArea = "History", PlanningPeriod = 6 },
                new TeacherCR { FullName = "Mr. Martinez", SubjectArea = "Computer Science", PlanningPeriod = 3 },
                new TeacherCR { FullName = "Ms. Lopez", SubjectArea = "Physical Education", PlanningPeriod = 4 }
            };
            _context.Teachers.AddRange(teachers);
            Teachers = await _context.Teachers.ToListAsync();
        }
    }
}
