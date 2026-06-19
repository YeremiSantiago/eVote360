using eVote360.Persistence.DependencyInjection;
using eVote360.Domain.DependecyInjection;
using eVote360.Shared.DependecyInjection;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using eVote360.Persistence.Context;
using eVote360.Persistence.Data;

namespace eVote360.Web
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();

            builder.Services.AddPersistenceLayerIoc(builder.Configuration);
            builder.Services.AddApplicationLayerIoc();
            builder.Services.AddSharedLayerIoc(builder.Configuration);

            builder.Services.AddAuthentication(options =>
            {
                options.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
                options.DefaultSignInScheme = CookieAuthenticationDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = CookieAuthenticationDefaults.AuthenticationScheme;
            })
            .AddCookie(options =>
            {
                options.LoginPath = "/Account/Login";
                options.AccessDeniedPath = "/Home/AccessDenied";
            });

            builder.Services.AddSingleton(builder.Configuration.GetSection("SmtpSettings"));
            builder.Services.AddSession(options =>
            {
                options.IdleTimeout = TimeSpan.FromMinutes(30);
                options.Cookie.HttpOnly = true;
                options.Cookie.IsEssential = true;
            });

            builder.Services.AddDbContext<AppDbContext>(options =>
            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));

                if (builder.Environment.IsDevelopment())
                {
                    options.EnableSensitiveDataLogging();
                    options.EnableDetailedErrors();
                }
            });

            var app = builder.Build();

            var webHostEnvironment = app.Services.GetRequiredService<IWebHostEnvironment>();
            var uploadsDir = Path.Combine(webHostEnvironment.WebRootPath, "uploads");
            var tempDir = Path.Combine(uploadsDir, "temp");
            var tessdataDir = Path.Combine(webHostEnvironment.ContentRootPath, "tessdata");

            Directory.CreateDirectory(uploadsDir);
            Directory.CreateDirectory(tempDir);
            Directory.CreateDirectory(tessdataDir);

          
            using (var scope = app.Services.CreateScope())
            {
                try
                {
                    await DataSeeder.SeedDefaultDataAsync(scope.ServiceProvider);
                }
                catch (Exception ex)
                {
                    var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
                    logger.LogError(ex, "Error al ejecutar migrations/seed en el arranque.");
                    throw;
                }
            }

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();
            app.UseRouting();

            app.UseAuthentication();
            app.UseAuthorization();
            app.UseSession();

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            await app.RunAsync();
        }
    }
}
