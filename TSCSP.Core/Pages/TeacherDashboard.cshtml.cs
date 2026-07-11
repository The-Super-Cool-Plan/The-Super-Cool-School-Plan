using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace TSCSP.Core.Pages
{
    [Authorize(Roles = "Teacher, Admin")]
    public class TeacherDashboardModel : PageModel
    {
        public void OnGet()
        {
        }
    }
}
