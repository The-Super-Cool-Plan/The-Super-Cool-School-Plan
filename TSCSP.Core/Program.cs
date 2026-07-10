using Microsoft.EntityFrameworkCore;
using ContextCollector;
using TSCSP.Core.Pages.Crud;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authentication.Cookies;
using Npgsql;
using TSCSP.Core.Data;

namespace TSCSP.Core
{
    public class Program
    {
        protected Program() { } // Prevents instantiation of the Program class

        private static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Read the configuration from appsettings.json, appsettings.Development.json, and environment variables
            string? connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

            // Database context
            builder.Services.AddDbContext<TSCSPCoreContext>(options =>
                options.UseNpgsql(connectionString));

            // Identity configuration
            builder.Services.AddDefaultIdentity<ApplicationUser>(options =>
                options.SignIn.RequireConfirmedAccount = true)
                .AddRoles<IdentityRole>()
                .AddEntityFrameworkStores<TSCSPCoreContext>();

            // Cookie authentication for login/logout
            builder.Services.ConfigureApplicationCookie(options =>
            {
                options.Cookie.HttpOnly = true;
                options.SlidingExpiration = true;
                options.ExpireTimeSpan = TimeSpan.FromMinutes(60);
                options.LoginPath = "/Account/Login";          // login page route
                options.AccessDeniedPath = "/Account/AccessDenied";
            });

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

                string[] roles = { "Admin", "Teacher", "Student" };

                foreach (var role in roles)
                {
                    if (!await roleManager.RoleExistsAsync(role))
                    {
                        await roleManager.CreateAsync(new IdentityRole(role));
                    }
                }

                // Assign Admin role to test user
                var testUser = await userManager.FindByEmailAsync("admin@test.com");
                if (testUser != null)
                {
                    await userManager.AddToRoleAsync(testUser, "Admin");
                }
            }

            if (!app.Environment.IsDevelopment())
            {
                Console.WriteLine("Files in /app:");
                foreach (var file in Directory.GetFiles("/app", "*", SearchOption.AllDirectories))
                {
                    Console.WriteLine(file);
                }
            }

            app.Run();
        }
    }
}
