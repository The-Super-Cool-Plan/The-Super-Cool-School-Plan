using Microsoft.EntityFrameworkCore;
using TSCSP.Core.Data;
using TSCSP.Core.Services;

namespace TSCSP.Core
{
    public class Program
    {
        protected Program() { } // Prevents instantiation of the Program class
        private static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Configuration.AddEnvironmentVariables();
            //Read the configuration from appsettings.json, appsettings.Development.json, and environment variables
            string? connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
            // Add services to the container.
            builder.Services.AddDbContext<TSCSPCoreContext>(options => options.UseNpgsql(connectionString));
            
            builder = SuperCoolSchoolAuth.SuperCoolAuth(builder);

            builder.Services.AddRazorPages();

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
