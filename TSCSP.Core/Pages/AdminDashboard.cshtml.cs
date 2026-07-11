using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TSCSP.Core.Data;

namespace TSCSP.Core.Pages
{
    [Authorize(Roles = "Admin")]
    public class AdminDashboardModel(TscspCoreContext context) : PageModel
    {

        public async Task OnGetAsync()
        {
        }
    }
}
