
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SkillSwap_Demo.Data;
using SkillSwap_Demo.Helpers;
using SkillSwap_Demo.Models;
using SkillSwap_Demo.Repositories.Implementations;
using SkillSwap_Demo.Repositories.Interfaces;
using SkillSwap_Demo.Services.Implementations;
using SkillSwap_Demo.Services.Interfaces;

namespace SkillSwap_Demo
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // ==========================================
            // 1. MVC CONFIGURATION
            // ==========================================
            builder.Services.AddControllersWithViews();

            // ==========================================
            // 2. DATABASE CONFIGURATION
            // ==========================================
            builder.Services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(
                    builder.Configuration.GetConnectionString("DefaultConnection")
                ));

            // ==========================================
            // 3. ASP.NET CORE IDENTITY CONFIGURATION
            // ==========================================
            builder.Services
                .AddIdentity<ApplicationUser, IdentityRole>(options =>
                {
                    // Password Configuration
                    options.Password.RequiredLength = 8;
                    options.Password.RequireUppercase = true;
                    options.Password.RequireLowercase = true;
                    options.Password.RequireDigit = true;
                    options.Password.RequireNonAlphanumeric = true;

                    // Email Configuration
                    options.User.RequireUniqueEmail = true;
                })
                .AddEntityFrameworkStores<ApplicationDbContext>()
                .AddDefaultTokenProviders();

            // ==========================================
            // 4. REPOSITORY DEPENDENCY INJECTION
            // ==========================================
            builder.Services.AddScoped<IUserRepository, UserRepository>();
            builder.Services.AddScoped<ISkillRepository, SkillRepository>();
            builder.Services.AddScoped<IUserSkillRepository, UserSkillRepository>();
            builder.Services.AddScoped<IMatchingRepository, MatchingRepository>();
            builder.Services.AddScoped<IExchangeRequestRepository, ExchangeRequestRepository>();
            builder.Services.AddScoped<ILearningSessionRepository, LearningSessionRepository>();
            builder.Services.AddScoped<IFeedbackRepository, FeedbackRepository>();
            builder.Services.AddScoped<IUserReportRepository, UserReportRepository>();
            builder.Services.AddScoped<IAdminUserRepository, AdminUserRepository>();

            // ==========================================
            // 5. SERVICE DEPENDENCY INJECTION
            // ==========================================
            builder.Services.AddScoped<IAuthService, AuthService>();
            builder.Services.AddScoped<IUserService, UserService>();
            builder.Services.AddScoped<ISkillService, SkillService>();
            builder.Services.AddScoped<IUserSkillService, UserSkillService>();
            builder.Services.AddScoped<IMatchingService, MatchingService>();
            builder.Services.AddScoped<IExchangeRequestService, ExchangeRequestService>();
            builder.Services.AddScoped<ILearningSessionService, LearningSessionService>();
            builder.Services.AddScoped<IFeedbackService, FeedbackService>();
            builder.Services.AddScoped<IUserReportService, UserReportService>();
            builder.Services.AddScoped<IAdminUserService, AdminUserService>();

            // ==========================================
            // 6. HTTP CONTEXT ACCESSOR
            // ==========================================
            builder.Services.AddHttpContextAccessor();

            var app = builder.Build();

            // ==========================================
            // 7. SEED IDENTITY ROLES
            // ==========================================
            using (var scope = app.Services.CreateScope())
            {
                var roleManager = scope.ServiceProvider
                    .GetRequiredService<RoleManager<IdentityRole>>();

                await RoleSeeder.SeedRolesAsync(roleManager);
            }

            // ==========================================
            // 8. HTTP REQUEST PIPELINE
            // ==========================================
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();

            app.UseRouting();

            // Authentication must execute before Authorization.
            app.UseAuthentication();
            app.UseAuthorization();

            app.MapStaticAssets();

            // Default MVC route.
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}
