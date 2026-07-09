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
        private static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            //Read the configuration from appsettings.json, appsettings.Development.json, and environment variables
            string? connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
            // Add services to the container.
            builder.Services.AddDbContext<TSCSPCoreContext>(options => options.UseNpgsql(connectionString));

            builder.Services.AddDefaultIdentity<ApplicationUser>(options => 
                options.SignIn.RequireConfirmedAccount = true)
                .AddRoles<IdentityRole>()
                .AddEntityFrameworkStores<TSCSPCoreContext>();

            builder.Services.AddRazorPages();

            //builder.Services.AddDefaultIdentity<IdentityUser>()
            //    .AddRoles<IdentityRole>();

            //// contribution by steedAngus aka James Elledge
            //builder.Services.ConfigureApplicationCookie(options =>
            //{
            //    options.Cookie.HttpOnly = true;
            //    options.SlidingExpiration = true;
            //    options.ExpireTimeSpan = TimeSpan.FromMinutes(60);
            //    options.LoginPath = "/Account/Login";
            //    options.AccessDeniedPath = "/Account/AccessDenied";
            //});

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseRouting();
            app.UseAuthentication();
            app.UseAuthorization();

            app.MapStaticAssets();
            
            app.MapRazorPages();
            // TODO app.MapGet("/crud/{entity}", CrudRouter.Handle);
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
