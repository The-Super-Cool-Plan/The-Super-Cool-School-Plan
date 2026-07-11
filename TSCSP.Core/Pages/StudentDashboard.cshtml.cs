using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace TSCSP.Core.Pages
{
    [Authorize(Roles = "Student, Admin")]
    public class StudentDashboardModel : PageModel
    {
        public void OnGet()
        {
        }
    }
}
