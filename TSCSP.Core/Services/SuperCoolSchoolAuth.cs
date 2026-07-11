using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using TSCSP.Core.Data;

namespace TSCSP.Core.Services
{
    public static class SuperCoolSchoolAuth
    {
        public static WebApplicationBuilder SuperCoolAuth(WebApplicationBuilder builder)
        {
            //DbBased Persistent Data Protection Keys
            builder.Services.AddDataProtection()
                .PersistKeysToDbContext<TscspCoreContext>();

            // Identity
            builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
            {
                // Password policy
                options.Password.RequiredLength = 12;
                options.Password.RequireDigit = true;
                options.Password.RequireUppercase = true;
                options.Password.RequireLowercase = true;
                options.Password.RequireNonAlphanumeric = true;

                // Lockout
                options.Lockout.MaxFailedAccessAttempts = 5;
                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(10);

                // User
                options.User.RequireUniqueEmail = true;
            })
                .AddEntityFrameworkStores<TscspCoreContext>()
                .AddDefaultTokenProviders();


            builder.Services.AddTransient<IEmailSender, TscspEmailSender>();

            //Cookie settings

           builder.Services.ConfigureApplicationCookie(options =>
           {
               options.Cookie.HttpOnly = true;
               options.SlidingExpiration = true;
               options.ExpireTimeSpan = TimeSpan.FromMinutes(60);
               options.LoginPath = "/Identity/Account/Login";
               options.AccessDeniedPath = "/Identity/Account/AccessDenied";
           });
            return builder;
        }
        
    }
    
}


