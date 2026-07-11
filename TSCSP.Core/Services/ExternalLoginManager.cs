using Microsoft.AspNetCore.Identity;
using TSCSP.Core.Data;

namespace TSCSP.Core.Services
{
    public class ExternalLoginManager
    {
        private readonly UserManager<ApplicationUser> _userManager;
        public ExternalLoginManager(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }
        public async Task AssignRoleClaimAsync(ApplicationUser user)
        {
            var claims = await _userManager.GetClaimsAsync(user);
            if (!claims.Any(c => c.Type == "role"))
            {
                // everyone from GitHub is a Student
                await _userManager.AddClaimAsync(user, new System.Security.Claims.Claim("role", "Student"));
            }
        }
    }
}
