using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Text.RegularExpressions;
using TSCSP.Core.Data;
using TSCSP.Core.Services;
using TSCSP.Core.Initializers;
using TSCSP.Core.Models.Profiles;
using Microsoft.IdentityModel.Tokens;

namespace TSCSP.Core
{
    public class Program
    {
        protected Program() { } // Prevents instantiation of the Program class

        private static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            //Read the configuration from appsettings.json, appsettings.Development.json, and environment variables
            string? connectionString = builder.Configuration.GetConnectionString("LinkFix");
            // Add services to the container.
            builder.Services.AddDbContext<TSCSPCoreContext>(options => options.UseNpgsql(connectionString));
            
            builder = SuperCoolSchoolAuth.SuperCoolAuth(builder);

            builder.Services.AddRazorPages();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Error");
                app.UseHsts();
            }

            app.UseRouting();
            app.UseAuthentication();
            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapRazorPages();

            // ROLE CREATION + TEST USER ASSIGNMENT
            using (var scope = app.Services.CreateScope())
            {
                var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
                var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
                var context = scope.ServiceProvider.GetRequiredService<TSCSPCoreContext>();
                var config = scope.ServiceProvider.GetRequiredService<IConfiguration>();

                if ("DEMO" == config["DEMO_MODE"])
                {
                    if (context.Teachers.IsNullOrEmpty()) DbInitializer.Initialize(context);
                    // Define allowed roles
                    var validRoles = new[] { "Admin", "Teacher", "Student" };

                    // Ensure roles exist
                    foreach (var role in validRoles)
                    {
                        if (!await roleManager.RoleExistsAsync(role))
                        {
                            await roleManager.CreateAsync(new IdentityRole(role));
                        }
                    }

                    // Regex: extract the first domain segment after @
                    // so to assign a user the teacher role register as *@teacher.*
                    // complete the registration then restart the app.
                    // We should look at setting up GitLab as our External login source
                    // then we can use the API to assign roles to teams
                    var regex = new Regex(@"^[^@]+@(?<role>[a-zA-Z]+)\.", RegexOptions.Compiled);

                    // Query ALL users
                    var users = await userManager.Users.ToListAsync();

                    foreach (var user in users)
                    {
                        if (string.IsNullOrWhiteSpace(user.Email))
                            continue;

                        var match = regex.Match(user.Email);

                        if (!match.Success)
                            continue;

                        var extracted = match.Groups["role"].Value.ToLowerInvariant();

                        // Map extracted domain segment → Identity role
                        var roleMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
                        {
                            { "admin", "Admin" },
                            { "teacher", "Teacher" },
                            { "student", "Student" }
                        };

                        if (!roleMap.TryGetValue(extracted, out var identityRole))
                            continue;

                        // Assign role if not already assigned
                        if (!await userManager.IsInRoleAsync(user, identityRole))
                        {
                            await userManager.AddToRoleAsync(user, identityRole);
                        }
                    }
                }
            }
            await app.RunAsync();
        }
    }
}
