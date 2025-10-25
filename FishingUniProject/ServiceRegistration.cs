using FishingUniProject.Data;
using FishingUniProject.Models;
using FishingUniProject.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace FishingUniProject
{
    public static class ServiceRegistration
    {
        public static void AddServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddScoped<EmailService>();
            services.AddDbContext<AppDbContext>(options =>
            {
                options.UseSqlServer("Server=.;Database=FishingUni;Trusted_Connection=True;TrustServerCertificate=True;");
            });
            services.AddIdentity<AppUser, IdentityRole>(options =>
            {
                options.Password.RequiredLength = 6;
                options.Password.RequireNonAlphanumeric = true;
                options.Password.RequireUppercase = true;
                options.Password.RequireLowercase = true;
                options.Password.RequireDigit = true;

                options.User.RequireUniqueEmail = true;
                options.SignIn.RequireConfirmedEmail = true;

                options.Lockout.MaxFailedAccessAttempts = 5;
                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
                options.Lockout.AllowedForNewUsers = true;
            }).AddRoles<IdentityRole>()
                   .AddEntityFrameworkStores<AppDbContext>()
               //.AddErrorDescriber<AzIdentityErrorDescriber>()
               .AddDefaultTokenProviders();

            services.AddHttpContextAccessor();



        }
    }
}
